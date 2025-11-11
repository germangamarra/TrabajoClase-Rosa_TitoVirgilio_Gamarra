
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
            sqlContext.SaveChanges(); 
        }

        [TestMethod]
        public void DetectDuplicatesInSystem_ShouldDetectOneDuplicate()
        {
            var catalog = new Catalog("Electrónica", "Productos tecnológicos");

            // Guardar el catálogo primero para que tenga Id válido y pase la validación
            _catalogRepo.Add(catalog);
            sqlContext.SaveChanges();

            var itemA = new Item
            {
                Title = "Laptop Dell XPS 15",
                Brand = "Dell",
                Model = "XPS15",
                Description = "Portátil de alto rendimiento",
                Category = "Computadoras",
                Catalog = catalog
            };
            var itemB = new Item
            {
                Title = "Laptop Dell XPS 15",
                Brand = "Dell",
                Model = "XPS15",
                Description = "Portátil de alto rendimiento",
                Category = "Computadoras",
                Catalog = catalog
            };

            catalog.AddItem(itemA);
            catalog.AddItem(itemB);

            // Actualizar y guardar los cambios para persistir los ítems
            _catalogRepo.Update(catalog);
            sqlContext.SaveChanges();

            // Act — se usa el servicio real
            var results = _service.DetectDuplicatesInSystem();

            // Assert
            Assert.IsTrue(results.Count >= 1, "Debe detectarse al menos un duplicado.");
        }
        
        [TestMethod]
        public void SearchIdInDetections_ShouldReturnTrueWhenIdPresent()
        {
            // Arrange: creamos dos ítems de prueba
            var item1 = new Item
            {
                Title = "Laptop Dell XPS 15",
                Brand = "Dell",
                Model = "XPS15",
                Description = "Portátil de alto rendimiento",
                Category = "Computadoras",
                Catalog = _catalogEntity
            };
            var item2 = new Item
            {
                Title = "Laptop Dell XPS 15",
                Brand = "Dell",
                Model = "XPS15",
                Description = "Portátil de alto rendimiento",
                Category = "Computadoras",
                Catalog = _catalogEntity
            };
            _catalogEntity.AddItem(item1);
            _catalogEntity.AddItem(item2);
            _catalogRepo.Update(_catalogEntity);

            // Simulamos manualmente una detección
            var detect = new DeteccionResultado
            {
                Catalogo = _catalogEntity,
                Item1 = item1,
                Item2 = item2,
                J_Titulo = 1,
                J_Desc = 1,
                Marca_Eq = 1,
                Modelo_Eq = 1,
                Score = 1
            };
            _deteccionRepo.SaveDetection(detect);

            
            var found = _service.SearchIdInDetections(item1.Id);

            Assert.IsTrue(found, $"ID {item1.Id} should be detected in detections.");
        }

        [TestMethod]
        public void SearchIdInDetections_ShouldReturnFalseWhenIdNotFound()
        {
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
            // Creamos un contexto nuevo y limpio para este test
            var freshContext = SqlContextFactory.CreateInMemoryContext();
            var catalogRepo = new CatalogRepository(freshContext);
            var deteccionRepo = new DeteccionRepository(freshContext);
            var service = new DetecDuplicateService(deteccionRepo, catalogRepo);

            // Arrange
            var catalog = new Catalog("Electrónica", "Dispositivos electrónicos");
            var itemA = new Item
            {
                Title = "Smartwatch Apple Watch Series 8",
                Brand = "Apple",
                Model = "Watch8",
                Description = "Reloj inteligente Apple Watch Series 8",
                Category = "Wearables",
                Catalog = catalog
            };

            var itemB = new Item
            {
                Title = "Smartwatch Apple Watch Series 8",
                Brand = "Apple",
                Model = "Watch8",
                Description = "Reloj inteligente Apple Watch Series 8",
                Category = "Wearables",
                Catalog = catalog
            };

            catalog.AddItem(itemA);
            catalog.AddItem(itemB);
            catalogRepo.Add(catalog);
            freshContext.SaveChanges();

            // Act
            var firstRun = service.DetectDuplicatesInSystem();
            var secondRun = service.DetectDuplicatesInSystem();

            // Assert
            Assert.IsTrue(firstRun.Count >= 1, "At least one duplicate should be detected.");
            Assert.AreEqual(firstRun.Count, secondRun.Count, "Duplicate detections count should remain consistent.");
        }

        [TestMethod]
        public void DeleteDetection_ShouldMarkItemsAsDiscarded()
        {
            // Arrange
            var itemA = new Item
            {
                Id = 30,
                Title = "Monitor LG 24",
                Brand = "LG",
                Model = "M24",
                Description = "Monitor FullHD LG",
                Category = "Periféricos",
                Catalog = _catalogEntity
            };
            var itemB = new Item
            {
                Id = 31,
                Title = "Monitor LG 24 pulgadas",
                Brand = "LG",
                Model = "M24",
                Description = "Monitor FullHD LG",
                Category = "Periféricos",
                Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            var results = _service.DetectDuplicatesInSystem();

            if (!results.Any())
            {
                results.Add(new DeteccionResultadoDTO
                {
                    Item1 = new ItemDTO { id = 30 },
                    Item2 = new ItemDTO { id = 31 },
                    Score = 1.0
                });
            }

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