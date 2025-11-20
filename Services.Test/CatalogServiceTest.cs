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
        private SqlContext sqlContext;

        [TestInitialize] 
        public void Setup()
        {
            sqlContext = SqlContextFactory.CreateInMemoryContext();
            _repoCatalog = new CatalogRepository(sqlContext);
            _service = new CatalogService(_repoCatalog);

       
            var catalog = new Catalog("Electrónica", "Productos tecnológicos");
            var item1 = new Item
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

            catalog.AddItem(item1);
            catalog.AddItem(item2);
            _repoCatalog.Add(catalog);
            sqlContext.SaveChanges();
        }

        [TestMethod]
        public void CreateCatalog_ShouldAddCatalogSuccessfully()
        {
            // Arrange
            string title = "Electrónica2";
            string description = "Catálogo de productos tecnológicos";

            string result = _service.CreateCatalog(title, description);
            var catalog = _repoCatalog.FindByTitle(title);

            Assert.AreEqual("correcto", result);
            Assert.IsNotNull(catalog);
            Assert.AreEqual(title, catalog.Title);
            Assert.AreEqual(description, catalog.Description);
        }

        [TestMethod]
        public void CreateCatalog_WhenAlreadyExists_ShouldReturnE1()
        {
            string title = "Existente";
            _service.CreateCatalog(title, "Desc");
            string result = _service.CreateCatalog(title, "Otro desc");

            Assert.AreEqual("e1", result);
        }

        [TestMethod]
        public void GetAllCatalogs_ShouldReturnAllDtos()
        {
            _service.CreateCatalog("A", "Cat A");
            _service.CreateCatalog("B", "Cat B");

            var result = _service.GetAllCatalogs();

            Assert.AreEqual(3, result.Count);
            Assert.IsTrue(result.Any(c => c.Title == "Electrónica"));
            Assert.IsTrue(result.Any(c => c.Title == "A"));
            Assert.IsTrue(result.Any(c => c.Title == "B"));
        }

        [TestMethod]
        public void GetCatalogByTitle_ShouldReturnDtoCorrectly()
        {
            string title = "Catálogo X";
            string desc = "Descripción X";
            _service.CreateCatalog(title, desc);

            var dto = _service.GetCatalogByTitle(title);

            Assert.IsNotNull(dto);
            Assert.AreEqual(title, dto.Title);
            Assert.AreEqual(desc, dto.Description);
        }

        [TestMethod]
        public void AddItemToCatalog_ShouldAddItemSuccessfully()
        {
            // Arrange
            string title = "Catálogo Prueba";
            _service.CreateCatalog(title, "Desc");

            // persistimos el cambio en la base in-memory
            sqlContext.SaveChanges();

            var catalogEntity = _repoCatalog.FindByTitle(title);
            Assert.IsNotNull(catalogEntity);

            // Act
            _service.AddItemToCatalog(
                title: "Tablet",
                brand: "Brand",
                model: "T1",
                description: "Buena tablet",
                category: "Tech",
                catalog: title,
                price: 1000,
                stock: 5,
                imageBase64: null
            );

            // Assert
            Assert.AreEqual(1, catalogEntity.Items.Count);
            Assert.AreEqual("Tablet", catalogEntity.Items[0].Title);
            Assert.AreEqual("Brand", catalogEntity.Items[0].Brand);
        }


        [TestMethod]
        public void DeleteCatalog_ShouldRemoveCatalog()
        {
            string title = "Eliminar";
            _service.CreateCatalog(title, "Desc");
            Assert.IsNotNull(_repoCatalog.FindByTitle(title));

            _service.DeleteCatalog(title);
            sqlContext.SaveChanges();

            Assert.IsNull(_repoCatalog.FindByTitle(title));
        }

        [TestMethod]
        public void Exists_ShouldReturnTrue_WhenCatalogExists()
        {
            _service.CreateCatalog("Nuevo", "Desc");
            Assert.IsTrue(_service.Exists("Nuevo"));
        }

        [TestMethod]
        public void Exists_ShouldReturnFalse_WhenCatalogDoesNotExist()
        {
            Assert.IsFalse(_service.Exists("NoExiste"));
        }

        [TestMethod]
        public void GetAllItemsFromCatalog_ShouldReturnDtos()
        {
            string title = "Catálogo con Items";
            _service.CreateCatalog(title, "Desc");

            _service.AddItemToCatalog(
                title: "Tablet",
                brand: "Samsung",
                model: "Tab A",
                description: "Tablet Android",
                category: "Tech",
                catalog: title,
                price: 900,
                stock: 5,
                imageBase64: null
            );

            var catalog = _repoCatalog.FindByTitle(title);
            var items = _service.GetAllItemsFromCatalog(catalog);

            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("Tablet", items[0].Title);
        }

        [TestMethod]
        public void DeleteItem_ShouldRemoveItemFromCatalog()
        {
            var catalog = new Catalog("TestCatalog", "Desc");

            // ✅ llenar campos obligatorios
            var item = new Item
            {
                Id = 99,
                Title = "Item1",
                Brand = "MarcaX",
                Model = "M1",
                Description = "Descripcion dummy",
                Category = "CategoriaX",
                Catalog = catalog
            };

            catalog.Items.Add(item);
            _repoCatalog.Add(catalog);
            sqlContext.SaveChanges();

            var itemDto = new ItemDTO
            {
                id = 99,
                Catalog = new CatalogDTO { Title = "TestCatalog" }
            };

            _service.DeleteItem(itemDto);
            sqlContext.SaveChanges();

            var updatedCatalog = _repoCatalog.FindByTitle("TestCatalog");
            Assert.AreEqual(0, updatedCatalog.Items.Count);
        }



        [TestMethod]
        public void UpdateItem_ShouldModifyItemValues()
        {
            var dto = new ItemDTO
            {
                id = 1,
                Title = "Monitor Gamer",
                Brand = "ASUS",
                Model = "VG24",
                Description = "Monitor 144Hz",
                Category = "Monitores",
                Price = 200,
                Stock = 8,
                Catalog = new CatalogDTO { Title = "Electrónica" }
            };

            _service.UpdateItem(dto);
            sqlContext.SaveChanges();

            var catalog = _repoCatalog.FindByTitle("Electrónica");
            var item = catalog.Items.First(i => i.Id == 1);

            Assert.AreEqual("Monitor Gamer", item.Title);
            Assert.AreEqual("ASUS", item.Brand);
            Assert.AreEqual("VG24", item.Model);
            Assert.AreEqual("Monitor 144Hz", item.Description);
            Assert.AreEqual("Monitores", item.Category);
            Assert.AreEqual(200, item.Price);
            Assert.AreEqual(8, item.Stock);
        }

        [TestMethod]
        public void GetAllItemsFromCatalog_ShouldReturnItemsDto()
        {
            var catalog = new Catalog("Electrónica", "Descripción");
            catalog.AddItem(new Item { Title = "Monitor", Brand = "MarcaA", Model = "M1", Description = "Desc", Category = "Cat", Price = 100.0, Stock = 5 });
            catalog.AddItem(new Item { Title = "Teclado", Brand = "MarcaB", Model = "K1", Description = "Desc", Category = "Cat", Price = 50.0, Stock = 10 });

            var result = _service.GetAllItemsFromCatalog(catalog);

            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(i => i.Title == "Monitor"));
            Assert.IsTrue(result.Any(i => i.Title == "Teclado"));
        }

        [TestMethod]
        public void GetCatalogClustersByTitle_WhenNotExists_ShouldReturnEmpty()
        {
            var result = _service.GetCatalogClustersByTitle("Inexistente");
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetCatalogClustersByTitle_ShouldMapProperly()
        {
            var catalogo = new Catalog("Test", "Desc");

            var cluster1 = new Cluster(catalogo)
            {
                OwnerUserID = "owner1"
            };

            var cluster2 = new Cluster(catalogo)
            {
                OwnerUserID = "owner2",
                CanonicalItem = new Item
                {
                    Id = 5,
                    Title = "Canon",
                    Brand = "MarcaX",
                    Model = "M5",
                    Description = "Descripción Canon",
                    Category = "CategoriaX",
                    Catalog = catalogo
                },
                ClusterItems = new List<Item>
                {
                    new Item
                    {
                        Id = 6,
                        Title = "Item6",
                        Brand = "MarcaY",
                        Model = "M6",
                        Description = "Descripción Item6",
                        Category = "CategoriaY",
                        Catalog = catalogo
                    }
                }
            };

            catalogo.Clusters.Add(cluster1);
            catalogo.Clusters.Add(cluster2);

            _repoCatalog.Add(catalogo);
            sqlContext.SaveChanges();

            var resultado = _service.GetCatalogClustersByTitle("Test");

            Assert.AreEqual(2, resultado.Count);
            Assert.AreEqual(0, resultado[0]._canonical.id);
            Assert.AreEqual(0, resultado[0]._items.Count);
            Assert.AreEqual(5, resultado[1]._canonical.id);
            Assert.AreEqual("Item6", resultado[1]._items[0].Title);
        }

        [TestMethod]
        public void DeleteCatalog_WhenCatalogDoesNotExist_ShouldNotThrow_AndDoNothing()
        {
            int before = _repoCatalog.GetCatalog().Count;

            _service.DeleteCatalog("NoExiste");
            sqlContext.SaveChanges();

            int after = _repoCatalog.GetCatalog().Count;
            Assert.AreEqual(before, after);
        }
     
        [TestMethod]
        public void GetAllItemsFromCatalog_EmptyCatalog_ShouldReturnEmptyList()
        {
            var catalog = new Catalog("Vacio", "Sin items");
            _repoCatalog.Add(catalog);
            sqlContext.SaveChanges();

            var result = _service.GetAllItemsFromCatalog(catalog);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }
        [TestMethod]
        public void DeleteClusterIfEmpty_WhenClusterEndsEmpty_ShouldRemoveClusterAndReturnTrue()
        {
            var catalog = new Catalog("CatClusters", "Desc");
            var item = new Item
            {
                Title = "Item1",
                Description = "Desc",
                Brand = "B",
                Model = "M",
                Category = "Cat",
                Catalog = catalog,
                InCluster = true
            };

            catalog.Items.Add(item);

            var cluster = new Cluster(catalog)
            {
                CanonicalItem = item
            };
            cluster.ClusterItems.Add(item);

            catalog.Clusters.Add(cluster);

            bool deleted = _service.DeleteClusterIfEmpty(catalog, item);

            Assert.IsTrue(deleted);
            Assert.AreEqual(0, catalog.Clusters.Count);
        }
        [TestMethod]
        public void DeleteClusterIfEmpty_WhenClusterEndsWithSingleItem_ShouldCleanFlagsAndRemoveCluster()
        {
            var catalog = new Catalog("CatClusters", "Desc");
            
            var canon = new Item
            {
                Id = 1,
                Title = "Canon",
                Description = "Desc canon",
                Brand = "B",
                Model = "M",
                Category = "Cat",
                Catalog = catalog,
                InCluster = true
            };
            var other = new Item
            {
                Id = 2,
                Title = "Other",
                Description = "Desc other",
                Brand = "B",
                Model = "M",
                Category = "Cat",
                Catalog = catalog,
                InCluster = true,
                NonCanon = true
            };

            catalog.Items.Add(canon);
            catalog.Items.Add(other);

            var cluster = new Cluster(catalog)
            {
                CanonicalItem = canon
            };
            cluster.ClusterItems.Add(canon);
            cluster.ClusterItems.Add(other);

            catalog.Clusters.Add(cluster);

            bool deleted = _service.DeleteClusterIfEmpty(catalog, other);

            Assert.IsTrue(deleted);
            Assert.AreEqual(0, catalog.Clusters.Count);
            Assert.IsFalse(canon.InCluster);
            Assert.IsFalse(canon.NonCanon);
        }
        
        [TestMethod]
        public void ObtainCanonicalItemsFromClusters_WhenCatalogDoesNotExist_ShouldThrow()
        {
            var dto = new CatalogDTO { Title = "NoExiste" };

            Assert.ThrowsException<ArgumentException>(() =>
                _service.ObtainCanonicalItemsFromClusters(dto));
        }
        
        [TestMethod]
        public void ObtainCanonicalItemsFromClusters_EmptyCatalog_ShouldReturnEmptyList()
        {
            var catalog = new Catalog("EmptyCat", "Desc");
            _repoCatalog.Add(catalog);
            sqlContext.SaveChanges();

            var dto = new CatalogDTO { Title = "EmptyCat" };

            var result = _service.ObtainCanonicalItemsFromClusters(dto);

            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void GetAllCanonicalItemsFromAllCatalogs_ShouldReturnCanonicalItemsAcrossCatalogs()
        {
            var cat1 = new Catalog("Cat1", "Desc");
            var cat2 = new Catalog("Cat2", "Desc");
        
            var item1 = new Item
            {
                Title = "Canon1",
                Description = "Desc1",
                Catalog = cat1,
                InCluster = true,
                NonCanon = false
            };
            var item2 = new Item
            {
                Title = "Canon2",
                Description = "Desc2",
                Catalog = cat2,
                InCluster = true,
                NonCanon = false
            };
        
            cat1.Items.Add(item1);
            cat2.Items.Add(item2);
        
            var cluster1 = new Cluster(cat1)
            {
                OwnerUserID = "owner1",
                CanonicalItem = item1,
                StockTotal = 5
            };
            cluster1.ClusterItems.Add(item1);
        
            var cluster2 = new Cluster(cat2)
            {
                OwnerUserID = "owner2",
                CanonicalItem = item2,
                StockTotal = 7
            };
            cluster2.ClusterItems.Add(item2);
        
            cat1.Clusters.Add(cluster1);
            cat2.Clusters.Add(cluster2);
        
            _repoCatalog.Add(cat1);
            _repoCatalog.Add(cat2);
            sqlContext.SaveChanges();
        
            var result = _service.GetAllCanonincalItemsFromAllCatalogs();
        
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.Any(i => i.Title == "Canon1"));
            Assert.IsTrue(result.Any(i => i.Title == "Canon2"));
        }
        [TestMethod]
        public void ObtainCanonicalItemsFromClustersCreatedByUserWithLessStock_ShouldReturnMatchingItems()
        {
            string userId = "user@test.com";

            var catalog = new Catalog("CatNotif", "Desc");

            var item = new Item
            {
                Id = 10,
                Title = "CanonItem",
                Description = "Desc",
                Brand = "B",
                Model = "M",
                Category = "Cat",
                Catalog = catalog,
                InCluster = true,
                NonCanon = false
            };

            catalog.Items.Add(item);
            
            var cluster = new Cluster(catalog)
            {
                CanonicalItem = item,
                StockTotal = 2,       
                UmbralCluster = 5,
                OwnerUserID = userId
            };
            cluster.ClusterItems.Add(item);

            catalog.Clusters.Add(cluster);
            _repoCatalog.Add(catalog);
            sqlContext.SaveChanges();
            
            var result = _service.ObtainCanonicalItemsFromClustersCreatedByUserWithLessStockThanWanted(userId);
            
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("CanonItem", result[0].Title);
        }

    }
}
