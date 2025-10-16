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
            // Leer todo el CSV en memoria
            using var reader = new StreamReader(csvStream, Encoding.UTF8);
            var lines = new List<string>();
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
                lines.Add(line);

            if (lines.Count == 0)
                throw new Exception("CSV vacío.");

            // Validar encabezados
            const string expectedHeader = "id,titulo,marca,modelo,descripcion,categoria,catalogo";
            if (lines[0].Trim().ToLower() != expectedHeader)
                throw new Exception($"Encabezados inválidos. Deben ser: {expectedHeader}");

            // Primera pasada: recopilar IDs explícitos
            var csvIds = new List<int>();
            foreach (var l in lines.Skip(1))
            {
                var fields = l.Split(',');
                if (fields.Length != 7)
                    throw new Exception($"Fila inválida: {l}");

                string idStr = fields[0].Trim();
                if (!string.IsNullOrEmpty(idStr))
                    csvIds.Add(int.Parse(idStr));
            }

            // Calcular el nextId usando CatalogService
            int nextId = _catalogService.GetNextItemId(csvIds);

            // Segunda pasada: procesar cada línea
            var importedItems = new List<Item>();
            var idsSet = new HashSet<int>();

            foreach (var l in lines.Skip(1))
            {
                var fields = l.Split(',');
                string idStr = fields[0].Trim();
                string titulo = fields[1].Trim();
                string marca = fields[2].Trim();
                string modelo = fields[3].Trim();
                string descripcion = fields[4].Trim();
                string categoria = fields[5].Trim();
                string catalogoTitulo = fields[6].Trim();

                if (string.IsNullOrEmpty(titulo) || string.IsNullOrEmpty(descripcion) || string.IsNullOrEmpty(catalogoTitulo))
                    throw new Exception("Título, descripción y catálogo son obligatorios.");

                int id = string.IsNullOrEmpty(idStr) ? nextId++ : int.Parse(idStr);

                if (!idsSet.Add(id))
                    throw new Exception($"Id duplicado: {id}");

                // Crear catálogo automáticamente si no existe
                var catalog = _catalogService.GetCatalogByTitleEntity(catalogoTitulo);
                if (catalog == null)
                {
                    _catalogService.AddCatalog(catalogoTitulo, "Catálogo creado desde importación");
                    catalog = _catalogService.GetCatalogByTitleEntity(catalogoTitulo);
                }

                _catalogService.GetCatalogByTitleEntity(catalogoTitulo);
                var item = new Item
                {
                    Id = id,
                    Title = titulo,
                    Brand = marca,
                    Model = modelo,
                    Description = descripcion,
                    Category = categoria,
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