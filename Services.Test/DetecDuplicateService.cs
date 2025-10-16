
using Repository;
using Domain;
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
            var resultados = _service.DetectarDuplicadosEnSistema();
            var detecciones = _deteccionRepo.GetAllDetects(); // <-- ahora usamos ObtenerTodas

            // Assert
            Assert.AreEqual(1, detecciones.Count);
            Assert.IsTrue(detecciones.First().Item1.Id == 1 || detecciones.First().Item2.Id == 1);
            Assert.IsTrue(resultados.Count > 0);
        }

        [TestMethod]
        public void SearchIdInDetections_DeberiaDetectarIdPresente()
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
            _service.DetectarDuplicadosEnSistema();
            var detecciones = _deteccionRepo.GetAllDetects();

            // Assert
            Assert.IsTrue(detecciones.Count > 0, "No se detectaron duplicados.");
            var anyId = detecciones.First().Item1.Id;
            Assert.IsTrue(_service.SearchIdInDetections(anyId),
                $"El ID {anyId} debería haberse detectado en las detecciones.");
        }

        [TestMethod]
        public void SearchIdInDetections_DeberiaRetornarFalseCuandoNoExiste()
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
            _service.DetectarDuplicadosEnSistema();
            var found = _service.SearchIdInDetections(999);

            // Assert
            Assert.IsFalse(found);
        }

        [TestMethod]
        public void DetectarDuplicados_NoDeberiaDuplicarDetecciones()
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
            _service.DetectarDuplicadosEnSistema();
            _service.DetectarDuplicadosEnSistema(); // Ejecutar nuevamente para probar duplicación
            var detecciones = _deteccionRepo.GetAllDetects();

            // Assert
            Assert.AreEqual(1, detecciones.Count, "No debería duplicar detecciones al ejecutarse nuevamente");
        }

        [TestMethod]
        public void EliminarDeteccion_DeberiaMarcarItemsComoDescartados()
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

            var resultados = _service.DetectarDuplicadosEnSistema();
            var resultadoDTO = resultados.First();

            // Act
            _service.EliminarDeteccion(resultadoDTO);
            var resultadosFiltrados = _service.DetectarDuplicadosEnSistema();

            // Assert
            Assert.IsFalse(resultadosFiltrados.Any(r =>
                r.Item1.id == resultadoDTO.Item1.id || r.Item2.id == resultadoDTO.Item2.id));
        }


        [TestMethod]
        public void EliminarDeteccion_DeteccionInexistente_NoAfectaEstado()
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

            var resultados = _service.DetectarDuplicadosEnSistema();

            // Act
            var deteccionInexistenteDTO = new DeteccionResultadoDTO
            {
                Item1 = new ItemDTO { id = 999 },
                Item2 = new ItemDTO { id = 998 }
            };
            _service.EliminarDeteccion(deteccionInexistenteDTO);

            // Assert
            var resultadosDespues = _service.DetectarDuplicadosEnSistema();
            Assert.AreEqual(resultados.Count, resultadosDespues.Count);
        }

[TestMethod]
        public void DetectarDuplicadosEnSistema_ItemsNoDuplicados_NoDetectaDuplicados()
        {
            // Arrange
            var itemA = new Item { Id = 200, Title = "Impresora", Brand = "HP", Model = "DeskJet", Description = "Impresora color", Category = "Impresoras", Catalog = _catalogEntity };
            var itemB = new Item { Id = 201, Title = "Router", Brand = "TP-Link", Model = "WR841", Description = "Router WiFi", Category = "Redes", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);
        
            // Act
            var resultados = _service.DetectarDuplicadosEnSistema();
        
            // Assert
            Assert.AreEqual(0, resultados.Count);
        }
        
[TestMethod]
        public void AgregarItemADuplicadoCluster_DeberiaAgregarItemsAlClusterCorrectamente()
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
            _service.AgregarItemADuplicadoCluster(itemADTO, itemBDTO, catalogDTO);
        
            // Assert
            var cluster = _catalogEntity.Clusters.FirstOrDefault();
            Assert.IsNotNull(cluster, "No se creó el cluster.");
            Assert.IsTrue(cluster.ClusterItems.Contains(itemA));
            Assert.IsTrue(cluster.ClusterItems.Contains(itemB));
            Assert.IsTrue(itemA.InCluster && itemB.InCluster);
        }
        
        [TestMethod]
        public void AgregarItemADuplicadoCluster_SiItemNoExiste_DeberiaLanzarExcepcion()
        {
            // Arrange
            var itemADTO = new ItemDTO { id = 999 };
            var itemBDTO = new ItemDTO { id = 51 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };
        
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
                _service.AgregarItemADuplicadoCluster(itemADTO, itemBDTO, catalogDTO));
        }
        
[TestMethod]
        public void AgregarItemADuplicadoCluster_CuandoItemYaEstaEnCluster_AgregaAlMismoClusterYActualizaFlags()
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
            _service.AgregarItemADuplicadoCluster(itemADTO, itemBDTO, catalogDTO);
        
            // Assert
            Assert.IsTrue(cluster.ClusterItems.Contains(itemB), "El ítem B no fue agregado al cluster existente.");
            Assert.IsTrue(itemA.InCluster && itemB.InCluster, "Los flags InCluster no se actualizaron correctamente.");
            Assert.AreEqual(cluster.CanonicalItem == itemA, !itemA.NonCanon, "El flag NonCanon de itemA no es correcto.");
            Assert.AreEqual(cluster.CanonicalItem == itemA, itemB.NonCanon, "El flag NonCanon de itemB no es correcto.");
        }
        
[TestMethod]
        public void AgregarItemADuplicadoCluster_ClusterExistente_ItemANoEsCanonical_FlagsCorrectos()
        {
            // Arrange
            var itemA = new Item { Id = 70, Title = "Tablet", Brand = "Samsung", Model = "TabA", Description = "Android", Category = "Tablets", Catalog = _catalogEntity };
            var itemB = new Item { Id = 71, Title = "Tablet Samsung", Brand = "Samsung", Model = "TabA", Description = "Android", Category = "Tablets", Catalog = _catalogEntity };
            _catalogEntity.AddItem(itemA);
            _catalogEntity.AddItem(itemB);
        
            var cluster = new Cluster(_catalogEntity);
            cluster.AddItemToCluster(itemA, cluster);
            cluster.CanonicalItem = itemB; // Forzar que el canonical sea itemB
            _catalogEntity.Clusters.Add(cluster);
        
            var itemADTO = new ItemDTO { id = 70 };
            var itemBDTO = new ItemDTO { id = 71 };
            var catalogDTO = new CatalogDTO { Title = _catalogEntity.Title };
        
            // Act
            _service.AgregarItemADuplicadoCluster(itemADTO, itemBDTO, catalogDTO);
        
            // Assert
            Assert.IsFalse(itemB.NonCanon);
            Assert.IsTrue(itemA.NonCanon);
        }
        
        [TestMethod]
        public void DeteccionResultadoDTO_GettersYClasification_CubrenTodo()
        {
            var catalogo = new CatalogDTO { Title = "Test" };
            var item1 = new ItemDTO { id = 1 };
            var item2 = new ItemDTO { id = 2 };

            var dto = new DeteccionResultadoDTO
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2,
                J_Titulo = 0.85,
                J_Desc = 0.65,
                Marca_Eq = 1,
                Modelo_Eq = 2,
                Score = 0.8
            };

            Assert.AreEqual(catalogo, dto.Catalogo);
            Assert.AreEqual(item1, dto.Item1);
            Assert.AreEqual(item2, dto.Item2);
            Assert.AreEqual(0.85, dto.J_Titulo);
            Assert.AreEqual(0.65, dto.J_Desc);
            Assert.AreEqual(1, dto.Marca_Eq);
            Assert.AreEqual(2, dto.Modelo_Eq);
            Assert.AreEqual(0.8, dto.Score);
            Assert.AreEqual("Duplicado sugerido", dto.Clasification);

            dto.Score = 0.65;
            Assert.AreEqual("Posible duplicado", dto.Clasification);

            dto.Score = 0.5;
            Assert.AreEqual("Sin relación", dto.Clasification);
        }
    }
}