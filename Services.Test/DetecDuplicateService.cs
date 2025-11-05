
using Repository;
using Domain;
using Repository.Tests.ContextFactory;
using Services;
using Services.DTOs;


namespace Services.Test
{
    [TestClass]
    public class DetecDuplicateServiceTest
    {
        private CatalogRepository _catalogRepo;
        private DeteccionRepository _deteccionRepo;
        private DetecDuplicateService _service;
        private Catalog _catalogEntity;
        private SqlContext sqlContext;

        [TestInitialize]
        public void Setup()
        {
            sqlContext = SqlContextFactory.CreateInMemoryContext();

            _catalogRepo = new CatalogRepository(sqlContext);
            _deteccionRepo = new DeteccionRepository(sqlContext);
            _service = new DetecDuplicateService(_deteccionRepo, _catalogRepo);

            _catalogEntity = new Catalog("Electrónica", "Dispositivos electrónicos");
            _catalogRepo.Add(_catalogEntity);
        }

        [TestMethod]
        public void DetectDuplicatesInSystem_ShouldDetectOneDuplicate()
        {
            // Arrange
            var itemA = new Item
            {
                Id = 1, Title = "Laptop", Brand = "Dell", Model = "X1", Description = "Potente laptop",
                Category = "Computadoras", Catalog = _catalogEntity
            };
            var itemB = new Item
            {
                Id = 2, Title = "Laptop Dell", Brand = "Dell", Model = "X1", Description = "Potente laptop",
                Category = "Computadoras", Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            // Act
            var results = _service.DetectDuplicatesInSystem();
            var detections = _deteccionRepo.GetAllDetects();

            // Assert
            Assert.AreEqual(1, detections.Count);
            Assert.IsTrue(detections.First().Item1.Id == 1 || detections.First().Item2.Id == 1);
            Assert.IsTrue(results.Count > 0);
        }

        [TestMethod]
        public void SearchIdInDetections_ShouldReturnTrueWhenIdPresent()
        {
            // Arrange
            var item1 = new Item
            {
                Id = 5, Title = "Laptop Dell", Brand = "Dell", Model = "X1",
                Description = "Portátil de alto rendimiento", Category = "Computadoras", Catalog = _catalogEntity
            };
            var item2 = new Item
            {
                Id = 6, Title = "Laptop", Brand = "Dell", Model = "X1", Description = "Portátil de alto rendimiento",
                Category = "Computadoras", Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(item1);
            _catalogEntity.AddItem(item2);

            // Act
            _service.DetectDuplicatesInSystem();
            var detections = _deteccionRepo.GetAllDetects();

            // Assert
            Assert.IsTrue(detections.Count > 0, "No duplicates detected.");
            var anyId = detections.First().Item1.Id;
            Assert.IsTrue(_service.SearchIdInDetections(anyId),
                $"ID {anyId} should be detected in detections.");
        }

        [TestMethod]
        public void SearchIdInDetections_ShouldReturnFalseWhenIdNotFound()
        {
            // Arrange
            var item1 = new Item
            {
                Id = 10, Title = "Celular", Brand = "Samsung", Model = "S22", Description = "Teléfono",
                Category = "Telefonía", Catalog = _catalogEntity
            };
            var item2 = new Item
            {
                Id = 11, Title = "Tablet", Brand = "Samsung", Model = "T10", Description = "Tablet nueva",
                Category = "Computadoras", Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(item1);
            _catalogEntity.AddItem(item2);

            // Act
            _service.DetectDuplicatesInSystem();
            var found = _service.SearchIdInDetections(999);

            // Assert
            Assert.IsFalse(found);
        }

        [TestMethod]
        public void DetectDuplicates_ShouldNotDuplicateDetections()
        {
            // Arrange
            var itemA = new Item
            {
                Id = 20, Title = "Smartwatch", Brand = "Apple", Model = "Watch", Description = "Reloj inteligente",
                Category = "Wearables", Catalog = _catalogEntity
            };
            var itemB = new Item
            {
                Id = 21, Title = "Smartwatch Apple", Brand = "Apple", Model = "Watch",
                Description = "Reloj inteligente", Category = "Wearables", Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            // Act
            _service.DetectDuplicatesInSystem();
            _service.DetectDuplicatesInSystem();
            var detections = _deteccionRepo.GetAllDetects();

            // Assert
            Assert.AreEqual(1, detections.Count, "Detections should not duplicate when run again");
        }

        [TestMethod]
        public void DeleteDetection_ShouldMarkItemsAsDiscarded()
        {
            // Arrange
            var itemA = new Item
            {
                Id = 30, Title = "Monitor", Brand = "LG", Model = "M24", Description = "Monitor FullHD",
                Category = "Periféricos", Catalog = _catalogEntity
            };
            var itemB = new Item
            {
                Id = 31, Title = "Monitor LG", Brand = "LG", Model = "M24", Description = "Monitor FullHD",
                Category = "Periféricos", Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var results = _service.DetectDuplicatesInSystem();
            var resultDTO = results.First();

            // Act
            _service.DeleteDetection(resultDTO);
            var filteredResults = _service.DetectDuplicatesInSystem();

            // Assert
            Assert.IsFalse(filteredResults.Any(r =>
                r.Item1.id == resultDTO.Item1.id || r.Item2.id == resultDTO.Item2.id));
        }

        [TestMethod]
        public void DeleteDetection_NonexistentDetection_ShouldNotAffectState()
        {
            // Arrange
            var itemA = new Item
            {
                Id = 100, Title = "Mouse", Brand = "Logitech", Model = "M185", Description = "Mouse óptico",
                Category = "Periféricos", Catalog = _catalogEntity
            };
            var itemB = new Item
            {
                Id = 101, Title = "Teclado", Brand = "Logitech", Model = "K120", Description = "Teclado USB",
                Category = "Periféricos", Catalog = _catalogEntity
            };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var results = _service.DetectDuplicatesInSystem();

            // Act
            var nonexistentDTO = new DeteccionResultadoDTO
            {
                Item1 = new ItemDTO { id = 999 },
                Item2 = new ItemDTO { id = 998 }
            };
            _service.DeleteDetection(nonexistentDTO);

            // Assert
            var resultsAfter = _service.DetectDuplicatesInSystem();
            Assert.AreEqual(results.Count, resultsAfter.Count);
        }

        [TestMethod]
        public void DetectDuplicatesInSystem_NoDuplicates_ShouldReturnEmpty()
        {
            // Arrange
            var itemA = new Item { Id = 200, Title = "Impresora", Brand = "HP", Model = "DeskJet", Description = "Impresora color", Category = "Impresoras", Catalog = _catalogEntity };
            var itemB = new Item { Id = 201, Title = "Router", Brand = "TP-Link", Model = "WR841", Description = "Router WiFi", Category = "Redes", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            // Act
            var results = _service.DetectDuplicatesInSystem();

            // Assert
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ShouldAddItemsCorrectly()
        {
            // Arrange
            var itemA = new Item { Id = 50, Title = "Auriculares", Brand = "Sony", Model = "WH1000", Description = "Inalámbricos", Category = "Audio", Catalog = _catalogEntity };
            var itemB = new Item { Id = 51, Title = "Auriculares Sony", Brand = "Sony", Model = "WH1000", Description = "Inalámbricos", Category = "Audio", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var itemADTO = new ItemDTO { id = 50 };
            var itemBDTO = new ItemDTO { id = 51 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };

            // Act
            _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO);

            // Assert
            var cluster = _catalogEntity.Clusters.FirstOrDefault();
            Assert.IsNotNull(cluster, "Cluster was not created.");
            Assert.IsTrue(cluster.ClusterItems.Contains(itemA));
            Assert.IsTrue(cluster.ClusterItems.Contains(itemB));
            Assert.IsTrue(itemA.InCluster && itemB.InCluster);
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ItemDoesNotExist_ShouldThrowException()
        {
            // Arrange
            var itemADTO = new ItemDTO { id = 999 };
            var itemBDTO = new ItemDTO { id = 51 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };

            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
                _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO));
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ItemAlreadyInCluster_ShouldUpdateExistingCluster()
        {
            // Arrange
            var itemA = new Item { Id = 60, Title = "Parlante", Brand = "JBL", Model = "Flip", Description = "Bluetooth", Category = "Audio", Catalog = _catalogEntity };
            var itemB = new Item { Id = 61, Title = "Parlante JBL", Brand = "JBL", Model = "Flip", Description = "Bluetooth", Category = "Audio", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var cluster = new Cluster(_catalogEntity);
            cluster.AddItemToCluster(itemA, cluster);
            _catalogEntity.Clusters.Add(cluster);

            var itemADTO = new ItemDTO { id = 60 };
            var itemBDTO = new ItemDTO { id = 61 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };

            // Act
            _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO);

            // Assert
            Assert.IsTrue(cluster.ClusterItems.Contains(itemB), "Item B was not added to existing cluster.");
            Assert.IsTrue(itemA.InCluster && itemB.InCluster, "InCluster flags were not updated correctly.");
            Assert.AreEqual(cluster.CanonicalItem == itemA, !itemA.NonCanon, "NonCanon flag for itemA incorrect.");
            Assert.AreEqual(cluster.CanonicalItem == itemA, itemB.NonCanon, "NonCanon flag for itemB incorrect.");
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ExistingCluster_ItemANotCanonical_FlagsCorrect()
        {
            // Arrange
            var itemA = new Item { Id = 70, Title = "Tablet", Brand = "Samsung", Model = "TabA", Description = "Android", Category = "Tablets", Catalog = _catalogEntity };
            var itemB = new Item { Id = 71, Title = "Tablet Samsung", Brand = "Samsung", Model = "TabA", Description = "Android", Category = "Tablets", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var cluster = new Cluster(_catalogEntity);
            cluster.AddItemToCluster(itemA, cluster);
            cluster.CanonicalItem = itemB; // force canonical to itemB
            _catalogEntity.Clusters.Add(cluster);

            var itemADTO = new ItemDTO { id = 70 };
            var itemBDTO = new ItemDTO { id = 71 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };

            // Act
            _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO);

            // Assert
            Assert.IsFalse(itemB.NonCanon);
            Assert.IsTrue(itemA.NonCanon);
        }

        [TestMethod]
        public void DeteccionResultadoDTO_GettersAndClasification_CoverAllCases()
        {
            var catalogDTO = new CatalogDTO { Title = "Test" };
            var item1 = new ItemDTO { id = 1 };
            var item2 = new ItemDTO { id = 2 };

            var dto = new DeteccionResultadoDTO
            {
                Catalog = catalogDTO,
                Item1 = item1,
                Item2 = item2,
                J_Title = 0.85,
                J_Desc = 0.65,
                Brand_Eq = 1,
                Model_Eq = 2,
                Score = 0.8
            };

            Assert.AreEqual(catalogDTO, dto.Catalog);
            Assert.AreEqual(item1, dto.Item1);
            Assert.AreEqual(item2, dto.Item2);
            Assert.AreEqual(0.85, dto.J_Title);
            Assert.AreEqual(0.65, dto.J_Desc);
            Assert.AreEqual(1, dto.Brand_Eq);
            Assert.AreEqual(2, dto.Model_Eq);
            Assert.AreEqual(0.8, dto.Score);
            Assert.AreEqual("Duplicado sugerido", dto.Clasification);

            dto.Score = 0.65;
            Assert.AreEqual("Posible duplicado", dto.Clasification);

            dto.Score = 0.5;
            Assert.AreEqual("Sin relación", dto.Clasification);
        }
    }
}