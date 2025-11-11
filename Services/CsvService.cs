using System.Globalization;
using System.Text;
using Domain;
using Microsoft.EntityFrameworkCore;
using Repository;

namespace Services;

public class CsvService
{
    private readonly CatalogRepository _catalogRepository;

    public CsvService(CatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository ?? throw new ArgumentNullException(nameof(catalogRepository));
    }

    public async Task<List<Item>> ImportCsvAsync(Stream csvStream)
    {
        if (csvStream == null)
            throw new ArgumentNullException(nameof(csvStream));

        using var reader = new StreamReader(csvStream, Encoding.UTF8, true, leaveOpen: true);
        var content = await reader.ReadToEndAsync();

        if (string.IsNullOrWhiteSpace(content))
            throw new Exception("El CSV está vacío.");

        var lines = content.Replace("\r\n", "\n").Replace('\r', '\n')
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .ToList();

        if (lines.Count < 2)
            throw new Exception("El CSV no contiene datos válidos.");

        const string expectedHeader = "id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen";
        if (!string.Equals(lines[0], expectedHeader, StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Encabezados inválidos. Se esperaba exactamente: {expectedHeader}");

        var dataLines = lines.Skip(1).ToList();

        if (dataLines.Count > 15)
            throw new Exception("El CSV no puede tener más de 15 ítems.");

        // Validar IDs duplicados
        var usedIds = new HashSet<int>();
        var explicitIds = new List<int>();
        foreach (var line in dataLines)
        {
            var parts = line.Split(',');
            var idStr = parts[0].Trim();
            if (!string.IsNullOrEmpty(idStr))
            {
                if (!int.TryParse(idStr, out var idVal) || idVal <= 0)
                    throw new Exception($"Id inválido en fila: {line}");
                if (!usedIds.Add(idVal))
                    throw new Exception($"Id duplicado en CSV: {idVal}");
                explicitIds.Add(idVal);
            }
        }

        int nextId = explicitIds.Count == 0 ? 1 : explicitIds.Max() + 1;
        var importedItems = new List<Item>();

        // Cache local de catálogos
        var catalogCache = new Dictionary<string, Catalog>(StringComparer.OrdinalIgnoreCase);
        var context = _catalogRepository._context;

        foreach (var line in dataLines)
        {
            var parts = line.Split(',');
            if (parts.Length != 10)
                throw new Exception($"Fila inválida: {line}");

            string idStr = parts[0].Trim();
            string title = parts[1].Trim();
            string brand = parts[2].Trim();
            string model = parts[3].Trim();
            string description = parts[4].Trim();
            string category = parts[5].Trim();
            string catalogTitle = parts[6].Trim();
            string priceStr = parts[7].Trim();
            string stockStr = parts[8].Trim();
            string imageStr = parts[9].Trim();

            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(title))
                throw new Exception("El título es obligatorio.");
            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("La descripción es obligatoria.");
            if (string.IsNullOrWhiteSpace(catalogTitle))
                throw new Exception("El catálogo es obligatorio.");

            if (!double.TryParse(priceStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || price <= 0)
                throw new Exception($"Precio inválido en fila: {line}");

            if (!int.TryParse(stockStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int stock) || stock < 0)
                throw new Exception($"Stock inválido en fila: {line}");

            // Buscar catálogo existente o crearlo (con cache local primero)
            Catalog catalog;
            if (!catalogCache.TryGetValue(catalogTitle, out catalog))
            {
                catalog = _catalogRepository.FindByTitle(catalogTitle);

                if (catalog == null)
                {
                    catalog = new Catalog(catalogTitle, "Creado automáticamente desde CSV");
                    _catalogRepository.Add(catalog);
                }

                // Asegurar lista de Items
                if (catalog.Items == null)
                    catalog.Items = new List<Item>();

                // Guardar en cache
                catalogCache[catalogTitle] = catalog;
            }

            // Resolver ID
            int id = string.IsNullOrWhiteSpace(idStr) ? nextId++ : int.Parse(idStr);

            // Evitar conflicto si ya existe un Item con ese ID
            if (context.Items.Any(i => i.Id == id))
                id = 0; // EF generará uno nuevo

            var localTracked = context.Items.Local.FirstOrDefault(i => i.Id == id);
            if (localTracked != null)
                context.Entry(localTracked).State = EntityState.Detached;

            // Crear y agregar el item
            var item = new Item
            {
                Id = id,
                Title = title,
                Brand = brand,
                Model = model,
                Description = description,
                Category = category,
                Catalog = catalog,
                Price = price,
                Stock = stock,
                Image = string.IsNullOrWhiteSpace(imageStr) ? null : imageStr
            };

            catalog.Items.Add(item);
            importedItems.Add(item);
        }

        // Guardar todo al final
        _catalogRepository.SaveChanges();

        return importedItems;
    }
}
