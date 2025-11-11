using System.Globalization;
using System.Text;
using Domain;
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

        // Verificar IDs explícitos únicos en CSV (solo para evitar duplicados en CSV mismo)
        var usedIds = new HashSet<int>();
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
            }
        }

        var importedItems = new List<Item>();

        // Cache local de catálogos y acceso al contexto para búsquedas directas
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

            // Obtener o crear catálogo (no ejecutar SaveChanges aquí)
            Catalog catalog;
            if (!catalogCache.TryGetValue(catalogTitle, out catalog))
            {
                catalog = _catalogRepository.FindByTitle(catalogTitle);
                if (catalog == null)
                {
                    catalog = new Catalog(catalogTitle, "Creado automáticamente desde CSV");
                    _catalogRepository.Add(catalog);
                }

                if (catalog.Items == null)
                    catalog.Items = new List<Item>();

                catalogCache[catalogTitle] = catalog;
            }

            // Si el CSV trae un ID explícito, intentar encontrar la entidad existente.
            if (!string.IsNullOrWhiteSpace(idStr) && int.TryParse(idStr, out int csvId))
            {
                // Buscar en BD el Item por id; si existe, actualizarlo (no crear uno nuevo con ID explícito)
                var existing = await context.Items.FindAsync(csvId);
                if (existing != null)
                {
                    // Actualizar propiedades del item existente
                    existing.Title = title;
                    existing.Brand = brand;
                    existing.Model = model;
                    existing.Description = description;
                    existing.Category = category;
                    existing.Price = price;
                    existing.Stock = stock;
                    existing.Image = string.IsNullOrWhiteSpace(imageStr) ? null : imageStr;

                    // Asegurar relación con catálogo
                    if (existing.Catalog == null || existing.Catalog.Id != catalog.Id)
                    {
                        existing.Catalog = catalog;
                        // también asegurar que el catálogo contenga la referencia si corresponde
                        if (!catalog.Items.Contains(existing))
                            catalog.Items.Add(existing);
                    }

                    importedItems.Add(existing);
                    continue; // pasar a la siguiente fila
                }
                // si no existe en BD, NO asignar el ID explícito para evitar intentar insertarlo en SQL Server
            }

            // Crear nuevo item sin asignar Id (Id = 0) para que EF/SQL Server genere el identity
            var newItem = new Item
            {
                Id = 0,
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

            catalog.Items.Add(newItem);
            importedItems.Add(newItem);
        }

        // Guardar todo en una sola operación
        _catalogRepository.SaveChanges();

        return importedItems;
    }
}
