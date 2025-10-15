
using Repository;
using Domain;


namespace Services.Test
{
    [TestClass]
    public class DetecDuplicateServiceTest
    {
        private CatalogRepository _catalogRepo;
        private DeteccionRepository _deteccionRepo;
        private DetecDuplicateService _service;
        private Catalog _catalogEntity;

        [TestInitialize]
        public void Setup()
        {
            _catalogRepo = new CatalogRepository();
            _deteccionRepo = new DeteccionRepository();
            _service = new DetecDuplicateService(_deteccionRepo, _catalogRepo);

            _catalogEntity = new Catalog("Electrónica", "Dispositivos electrónicos");
            _catalogRepo.Add(_catalogEntity);
        }

        [TestMethod]
        public void DetectarDuplicadosEnSistema_DeberiaDetectarUnDuplicado()
        {
            // Arrange
            var itemA = new Item { Id = 1, Title = "Laptop", Brand = "Dell", Model = "X1", Description = "Potente laptop", Category = "Computadoras", Catalog = _catalogEntity };
            var itemB = new Item { Id = 2, Title = "Laptop Dell", Brand = "Dell", Model = "X1", Description = "Potente laptop", Category = "Computadoras", Catalog = _catalogEntity };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);

            // Act
            var resultados = _service.DetectarDuplicadosEnSistema();
            var detecciones = _service.ObtenerDetecciones();

            // Assert
            Assert.AreEqual(1, detecciones.Count);
            Assert.IsTrue(detecciones.First().Item1.Id == 1 || detecciones.First().Item2.Id == 1);
        }

     
       [TestMethod]
       public void SearchIdInDetections_DeberiaDetectarIdPresente()
       {
           // Arrange
           _catalogRepo.Add(_catalogEntity);

           var item1 = new Item
           {
               Id = 5,
               Title = "Laptop Dell",
               Brand = "Dell",
               Model = "X1",
               Description = "Portátil de alto rendimiento",
               Category = "Computadoras",
               Catalog = _catalogEntity
           };

           var item2 = new Item
           {
               Id = 6,
               Title = "Laptop",
               Brand = "Dell",
               Model = "X1",
               Description = "Portátil de alto rendimiento",
               Category = "Computadoras",
               Catalog = _catalogEntity
           };

           _catalogEntity.AddItem(item1);
           _catalogEntity.AddItem(item2);

           
           _service.DetectarDuplicadosEnSistema();
           var detections = _service.ObtenerDetecciones();

       
           Assert.IsTrue(detections.Count > 0, "No se detectaron duplicados.");

           var anyId = detections.First().Item1.Id;
           
           Assert.IsTrue(_service.SearchIdInDetections(anyId),
               $"El ID {anyId} debería haberse detectado en las detecciones.");
       }


        [TestMethod]
        public void SearchIdInDetections_DeberiaRetornarFalseCuandoNoExiste()
        {
            // Arrange
            var item1 = new Item { Id = 10, Title = "Celular", Brand = "Samsung", Model = "S22", Description = "Teléfono", Category = "Telefonía", Catalog = _catalogEntity };
            var item2 = new Item { Id = 11, Title = "Tablet", Brand = "Samsung", Model = "T10", Description = "Tablet nueva", Category = "Computadoras", Catalog = _catalogEntity };

            _catalogEntity.AddItem(item1);
            _catalogEntity.AddItem(item2);
            _catalogRepo.Add(_catalogEntity);

            _service.DetectarDuplicadosEnSistema();

            // Act
            var found = _service.SearchIdInDetections(999);

            // Assert
            Assert.IsFalse(found);
        }

        [TestMethod]
        public void ObtenerDetecciones_DeberiaRetornarListaNoVacia()
        {
            // Arrange
            var itemA = new Item { Id = 100, Title = "Mouse", Brand = "Logitech", Model = "M220", Description = "Ratón inalámbrico", Category = "Periféricos", Catalog = _catalogEntity };
            var itemB = new Item { Id = 101, Title = "Mouse Logitech", Brand = "Logitech", Model = "M220", Description = "Ratón inalámbrico", Category = "Periféricos", Catalog = _catalogEntity };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);
            _catalogRepo.Add(_catalogEntity);

            // Act
            _service.DetectarDuplicadosEnSistema();
            var detections = _service.ObtenerDetecciones();

            // Assert
            Assert.IsNotNull(detections);
            Assert.IsTrue(detections.Count > 0, "Debería haber al menos una detección");
        }

        [TestMethod]
        public void DetectarDuplicados_NoDeberiaDuplicarDetecciones()
        {
            // Arrange
            var itemA = new Item { Id = 20, Title = "Smartwatch", Brand = "Apple", Model = "Watch", Description = "Reloj inteligente", Category = "Wearables", Catalog = _catalogEntity };
            var itemB = new Item { Id = 21, Title = "Smartwatch Apple", Brand = "Apple", Model = "Watch", Description = "Reloj inteligente", Category = "Wearables", Catalog = _catalogEntity };

            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);
            _catalogRepo.Add(_catalogEntity);

            // Act
            _service.DetectarDuplicadosEnSistema();
            _service.DetectarDuplicadosEnSistema(); // llamada repetida
            var detections = _service.ObtenerDetecciones();

            // Assert
            Assert.AreEqual(1, detections.Count, "No debería duplicar detecciones al ejecutarse nuevamente");
        }
    }
}

