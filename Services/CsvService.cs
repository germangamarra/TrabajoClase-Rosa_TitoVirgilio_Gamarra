namespace Services;

using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using Domain;

public class CsvService
{
    private readonly CatalogService _catalogService;

    public CsvService(CatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    public async Task<List<Item>> ImportCsvAsync(Stream csvStream)
    {
        using var reader = new StreamReader(csvStream, Encoding.UTF8);
        var lines = new List<string>();
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
            lines.Add(line);

        if (lines.Count == 0)
            throw new Exception("El archivo CSV está vacío.");

        const string expectedHeader = "id,titulo,marca,modelo,descripcion,categoria,catalogo,precio,stock,imagen";
        if (lines[0].Trim().ToLower() != expectedHeader)
            throw new Exception($"Encabezados inválidos. Deben ser: {expectedHeader}");

        var csvIds = new List<int>();
        foreach (var l in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(l)) continue;
            var fields = l.Split(',');
            if (fields.Length != 10)
                throw new Exception($"Fila inválida: {l}");

            string idStr = fields[0].Trim();
            if (!string.IsNullOrEmpty(idStr) && int.TryParse(idStr, out int idParsed))
                csvIds.Add(idParsed);
        }

        int nextId = _catalogService.GetNextItemId(csvIds);
        var importedItems = new List<Item>();
        var idsSet = new HashSet<int>();

        foreach (var l in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(l)) continue;
            var fields = l.Split(',');
            if (fields.Length != 10)
                throw new Exception($"Fila inválida: {l}");

            string idStr = fields[0].Trim();
            string titulo = fields[1].Trim();
            string marca = fields[2].Trim();
            string modelo = fields[3].Trim();
            string descripcion = fields[4].Trim();
            string categoria = fields[5].Trim();
            string catalogoTitulo = fields[6].Trim();
            string precioStr = fields[7].Trim();
            string stockStr = fields[8].Trim();
            string imagenStr = fields[9].Trim();

            if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(catalogoTitulo))
                throw new Exception("Título, descripción y catálogo son obligatorios.");

            double precio = 0;
            if (!string.IsNullOrEmpty(precioStr) && double.TryParse(precioStr, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedPrice))
                precio = parsedPrice;
            else
                precio = 0;

            int stock = 0;
            if (!string.IsNullOrEmpty(stockStr) && int.TryParse(stockStr, out int parsedStock))
                stock = parsedStock;

            if (precio < 0)
                throw new Exception($"El precio debe ser mayor o igual que 0 (línea: {l})");
            if (stock < 0)
                throw new Exception($"El stock debe ser mayor o igual que 0 (línea: {l})");

            int id = string.IsNullOrEmpty(idStr) ? nextId++ : int.Parse(idStr);
            if (!idsSet.Add(id))
                throw new Exception($"Id duplicado en CSV: {id}");

            var catalog = _catalogService.GetCatalogByTitleEntity(catalogoTitulo);
            if (catalog == null)
            {
                _catalogService.AddCatalog(catalogoTitulo, "Catálogo creado desde importación CSV");
                catalog = _catalogService.GetCatalogByTitleEntity(catalogoTitulo);
            }

            var item = new Item
            {
                Id = id,
                Title = titulo,
                Brand = marca,
                Model = modelo,
                Description = descripcion,
                Category = categoria,
                Price = precio,
                Stock = stock,
                Image = string.IsNullOrEmpty(imagenStr) ? null : imagenStr,
                InCluster = false,
                NonCanon = false,
                Catalog = catalog
            };

            importedItems.Add(item);
            catalog.Items.Add(item);
        }

        if (importedItems.Count > 15)
            throw new Exception("El CSV no puede tener más de 15 ítems.");

        return importedItems;
    }
}
