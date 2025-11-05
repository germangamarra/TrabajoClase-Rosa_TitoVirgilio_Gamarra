using System.Text;
using Domain;
using Repository;
using Repository.Tests.ContextFactory;
using Services.DTOs;

namespace Services.Test
{
    [TestClass]
    public class CatalogServiceTest
    {
        private CatalogRepository _repoCatalog;
        private CatalogService _service;
        private AuditService _auditService;
        private SessionManager _sessionManager;
        private SqlContext sqlContext;

        [TestInitialize]
        public void Setup()
        {
        sqlContext = SqlContextFactory.CreateInMemoryContext();
        _repoCatalog = new CatalogRepository(sqlContext);
        _auditService = new AuditService();
        _sessionManager = new SessionManager();
        _service = new CatalogService(_repoCatalog, _auditService, _sessionManager);

            var catalog = new Catalog("Electrónica", "Productos tecnológicos");
            var item = new Item
            {
                Id = 1,
                Title = "Monitor",
                Brand = "LG",
                Model = "M24",
                Description = "Monitor FullHD",
                Category = "Periféricos",
                Catalog = catalog
            };

            var item2 = new Item
            {
                Id = 2,
                Title = "Teclado",
                Brand = "Logitech",
                Model = "K120",
                Description = "Teclado USB",
                Category = "Periféricos",
                Catalog = catalog
            };
            catalog.AddItem(item2);

            catalog.AddItem(item);

            _repoCatalog.Add(catalog);
        }

        [TestMethod]
        public void CreateCatalog_ShouldAddCatalogSuccessfully()
        {
            // Arrange
            string title = "Electrónica2";
            string description = "Catálogo de productos tecnológicos";

            // Act
            string created = _service.CreateCatalog(title, description);
            var catalog = _repoCatalog.FindByTitle(title);

            // Assert
            Assert.AreEqual("correcto", created);
            Assert.IsNotNull(catalog);
            Assert.AreEqual(title, catalog.Title);
            Assert.AreEqual(description, catalog.Description);
        }

        [TestMethod]
        public void CreateCatalog_WhenAlreadyExists_ShouldReturnFalse()
        {
            // Arrange
            string title = "Repetido";
            string description = "Catálogo inicial";
            _service.CreateCatalog(title, description);

            // Act
            string created = _service.CreateCatalog(title, "Otro desc");

            // Assert
            Assert.AreEqual("e1", created);
        }

        [TestMethod]
        public void GetAllCatalogs_ShouldReturnDtos()
        {
            _service.CreateCatalog("A", "Cat A");
            _service.CreateCatalog("B", "Cat B");

            var result = _service.GetAllCatalogs();

            Assert.AreEqual(3, result.Count);
            Assert.AreEqual("Electrónica", result[0].Title);
            Assert.AreEqual("A", result[1].Title);
            Assert.AreEqual("B", result[2].Title);
        }

        [TestMethod]
        public void GetCatalogByTitle_ShouldReturnCorrectDto()
        {
            // Arrange
            string title = "Catálogo X";
            string description = "Descripción X";
            _service.CreateCatalog(title, description);

            // Act
            var dto = _service.GetCatalogByTitle(title);

            // Assert
            Assert.IsNotNull(dto);
            Assert.AreEqual(title, dto.Title);
            Assert.AreEqual(description, dto.Description);
        }

        [TestMethod]
        public void AddItemToCatalog_ShouldAddItemSuccessfully()
        {
            // Arrange
            string title = "Catálogo Prueba";
            _service.CreateCatalog(title, "Desc");
            var catalogEntity = _repoCatalog.FindByTitle(title);

            // Act
            _service.AddItemToCatalog(
                title: "Smartphone",
                brand: "TechBrand",
                model: "TB100",
                description: "Celular de alta gama",
                category: "Tecnología",
                catalog: title
            );

            // Assert
            Assert.AreEqual(1, catalogEntity.Items.Count);
            Assert.AreEqual("Smartphone", catalogEntity.Items[0].Title);
            Assert.AreEqual("TechBrand", catalogEntity.Items[0].Brand);
        }

        [TestMethod]
        public void DeleteCatalog_ShouldRemoveCatalog()
        {
            // Arrange
            string title = "Catálogo a borrar";
            _service.CreateCatalog(title, "Desc");
            Assert.IsNotNull(_repoCatalog.FindByTitle(title));

            // Act
            _service.DeleteCatalog(title);

            // Assert
            Assert.IsNull(_repoCatalog.FindByTitle(title));
        }

        [TestMethod]
        public void Exists_ShouldReturnTrueWhenCatalogExists()
        {
            _service.CreateCatalog("Existente", "Desc");
            Assert.IsTrue(_service.Exists("Existente"));
        }

        [TestMethod]
        public void Exists_ShouldReturnFalseWhenCatalogNotExists()
        {
            Assert.IsFalse(_service.Exists("NoExiste"));
        }

        [TestMethod]
        public void GetAllItemsFromCatalog_ShouldReturnItemDtos()
        {
            // Arrange
            string title = "Catálogo con Items";
            _service.CreateCatalog(title, "Desc");
            _service.AddItemToCatalog("Tablet", "Brand", "T1", "Buena tablet", "Tech", title);
            var catalogEntity = _repoCatalog.FindByTitle(title);
            var catalogDto = new CatalogDTO { Title = title, Description = "Desc" };

            // Act
            var items = _service.GetAllItemsFromCatalog(catalogEntity);

            // Assert
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("Tablet", items[0].Title);
        }

        [TestMethod]

        public void DeleteItem_ItemExists_RemovesItem()
        {
            // Crear catálogo y agregar ítem
            var catalog = new Catalog("TestCatalog", "Desc");
            var item = new Item { Id = 1, Title = "Item1" };
            catalog.Items.Add(item);
            _repoCatalog.Add(catalog);

            var itemDto = new ItemDTO { id = 1, Catalog = new CatalogDTO { Title = "TestCatalog" } };
            _service.DeleteItem(itemDto);

            var updatedCatalog = _repoCatalog.FindByTitle("TestCatalog");
            Assert.AreEqual(0, updatedCatalog.Items.Count);
        }

        [TestMethod]
        public void DeleteItem_DeberiaEliminarItemYRegistrarAuditoria()
        {
            // Arrange
            var catalog = _repoCatalog.FindByTitle("Electrónica");
            var item = catalog.Items[0];

            var itemDto = new ItemDTO
            {
                id = item.Id,
                Title = item.Title,
                Catalog = new CatalogDTO { Title = catalog.Title, Description = catalog.Description }
            };

            // Act
            _service.DeleteItem(itemDto);

            // Assert
            var catalogDespues = _repoCatalog.FindByTitle("Electrónica");
            Assert.AreEqual(1, catalogDespues.Items.Count);
        }


        [TestMethod]
        public void UpdateItem_DeberiaActualizarCamposYRegistrarAuditoria()
        {
            // Arrange
            var itemDto = new ItemDTO
            {
                id = 1,
                Title = "Monitor Gamer",
                Brand = "ASUS",
                Model = "VG24",
                Description = "Monitor 144Hz",
                Category = "Monitores",
                Catalog = new CatalogDTO { Title = "Electrónica", Description = "Productos tecnológicos" }
            };

            // Act
            _service.UpdateItem(itemDto);

            // Assert
            var catalog = _repoCatalog.FindByTitle("Electrónica");
            var itemActualizado = catalog.Items.Find(i => i.Id == 1);

            Assert.IsNotNull(itemActualizado);
            Assert.AreEqual("Monitor Gamer", itemActualizado.Title);
            Assert.AreEqual("ASUS", itemActualizado.Brand);
            Assert.AreEqual("VG24", itemActualizado.Model);
            Assert.AreEqual("Monitor 144Hz", itemActualizado.Description);
            Assert.AreEqual("Monitores", itemActualizado.Category);
        }

        [TestMethod]
        public void GetAllItemsFromCatalog_DeberiaRetornarListaDeItemsDTO()
        {
            // Arrange
            var catalogDto = new CatalogDTO
            {
                Title = "Electrónica",
                Description = "Productos tecnológicos"
            };

            // Act
            var result = _service.GetAllItemsFromCatalog(catalogDto);

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(i => i.Title == "Monitor"));
            Assert.IsTrue(result.Any(i => i.Title == "Teclado"));
            Assert.AreEqual("LG", result.First(i => i.Title == "Monitor").Brand);
        }

        [TestMethod]
        public void GetCatalogClustersByTitle_CuandoCatalogoNoExiste_DeberiaRetornarListaVacia()
        {
            var resultado = _service.GetCatalogClustersByTitle("NoExiste");
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }

        [TestMethod]
        public void GetCatalogClustersByTitle_CuandoCatalogoTieneClustersVariados_DeberiaMapearCorrectamente()
        {
            // Arrange
            var catalogo = new Catalog("Test", "Desc");
            var cluster1 = new Cluster(catalogo); // canonical nulo, items vacío
            var cluster2 = new Cluster(catalogo)
            {
                CanonicalItem = new Item { Id = 5, Title = "Canon", Brand = null, NonCanon = false, InCluster = false },
                ClusterItems = new List<Item>
                    { new Item { Id = 6, Title = "Item6", Brand = null, NonCanon = true, InCluster = false } }
            };
            catalogo.Clusters.Add(cluster1);
            catalogo.Clusters.Add(cluster2);
            _repoCatalog.Add(catalogo);

            // Act
            var resultado = _service.GetCatalogClustersByTitle("Test");

            // Assert
            Assert.AreEqual(2, resultado.Count);
            Assert.AreEqual(0, resultado[0]._canonical.id);
            Assert.AreEqual(0, resultado[0]._items.Count);
            Assert.AreEqual(5, resultado[1]._canonical.id);
            Assert.AreEqual("Item6", resultado[1]._items[0].Title);
        }

        [TestMethod]
        public async Task ImportCsvAsync_NoSolapaIdsConExistentes()
        {
            // Preparar repositorio y servicios simulados
           
            var audit = new AuditService();
            var session = new SessionManager();
            var catalogService = new CatalogService(_repoCatalog,audit, session);
            var csvService = new CsvService(catalogService);

            // Crear catálogo e ítems existentes
            var catalog = new Catalog("Electrónica", "Catálogo de prueba");
            catalog.Items.Add(new Item { Id = 1, Title = "TV", Catalog = catalog });
            catalog.Items.Add(new Item { Id = 2, Title = "Radio", Catalog = catalog });
            _repoCatalog.Add(catalog);

            // CSV con IDs 2 (duplicado) y vacío (debe asignar incremental)
            var csv = "id,titulo,marca,modelo,descripcion,categoria,catalogo\n" +
                      "2,Tablet,Samsung,TabA,Tablet Android,Electrónica,Electrónica\n" +
                      ",Laptop,HP,Pavilion,Laptop Windows,Electrónica,Electrónica\n";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

            // Ejecutar importación y capturar excepción por ID duplicado
            await Assert.ThrowsExceptionAsync<Exception>(async () => { await csvService.ImportCsvAsync(stream); });

            // CSV sin IDs duplicados
            csv = "id,titulo,marca,modelo,descripcion,categoria,catalogo\n" +
                  "3,Tablet,Samsung,TabA,Tablet Android,Electrónica,Electrónica\n" +
                  ",Laptop,HP,Pavilion,Laptop Windows,Electrónica,Electrónica\n";
            stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));
            var items = await csvService.ImportCsvAsync(stream);

            // Verificar que los IDs sean únicos y mayores que los existentes
            var ids = new HashSet<int>(catalog.Items.Select(i => i.Id));
            foreach (var item in items)
            {
                Assert.IsFalse(ids.Contains(item.Id));
                ids.Add(item.Id);
            }
        }
    }
}
