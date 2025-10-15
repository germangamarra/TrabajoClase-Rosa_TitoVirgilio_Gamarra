using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;
using Repository;
using Domain;
using Services.DTOs;
using System.Collections.Generic;

namespace Services.Test
{
    [TestClass]
    public class ItemServiceTest
    {
        private CatalogRepository _catalogRepo = null!;
        private ItemService _service = null!;
        private Catalog _catalogEntity = null!;
        private DetecDuplicateService _duplicateService = null!;
        private AuditService _auditService = null!;
        private SessionManager _session = null!;

        [TestInitialize]
        public void Setup()
        {
            // Crear repositorios y dependencias necesarias
            _catalogRepo = new CatalogRepository();
            _duplicateService = new DetecDuplicateService(new DeteccionRepository(), _catalogRepo);
            _auditService = new AuditService();
            _session = new SessionManager();

            // Crear el servicio principal con todas las dependencias
            _service = new ItemService(_duplicateService, _auditService, _session, _catalogRepo);

            // Crear y registrar un catálogo de prueba
            _catalogEntity = new Catalog("Catálogo Principal", "Descripción principal");
            _catalogRepo.Add(_catalogEntity);
        }

        [TestMethod]
        public void AddItemOnCatalog_ShouldAddItemSuccessfully()
        {
            var newItem = new Item
            {
                Title = "Smartwatch",
                Brand = "FitTech",
                Model = "FT100",
                Description = "Reloj inteligente con GPS",
                Category = "Tecnología"
            };

            _service.AddItemOnCatalog(_catalogEntity, newItem, "usuarioTest");

            Assert.AreEqual(1, _catalogEntity.Items.Count);
            Assert.AreEqual("Smartwatch", _catalogEntity.Items[0].Title);
            Assert.AreEqual("FitTech", _catalogEntity.Items[0].Brand);
        }

        [TestMethod]
        public void GetItemById_ShouldReturnCorrectDto()
        {
            var item = new Item
            {
                Id = 10,
                Title = "Auriculares",
                Brand = "SoundPro",
                Model = "SP200",
                Description = "Auriculares con cancelación de ruido",
                Category = "Audio",
                Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(item);

            var catalogDto = new CatalogDTO { Title = _catalogEntity.Title };

            var dto = _service.GetItemById(catalogDto, 10);

            Assert.IsNotNull(dto);
            Assert.AreEqual("Auriculares", dto.Title);
            Assert.AreEqual("SoundPro", dto.Brand);
            Assert.AreEqual("Audio", dto.Category);
        }

        [TestMethod]
        public void GetAllItems_ShouldReturnAllItemsInCatalog()
        {
            var item1 = new Item { Title = "Tablet", Brand = "TabTech", Category = "Tecnología" };
            var item2 = new Item { Title = "Cámara", Brand = "CamPro", Category = "Fotografía" };

            _service.AddItemOnCatalog(_catalogEntity, item1, "usuarioTest");
            _service.AddItemOnCatalog(_catalogEntity, item2, "usuarioTest");

            var catalogDto = new CatalogDTO { Title = _catalogEntity.Title };

            var result = _service.GetAllItems(catalogDto);

            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Tablet", result[0].Title);
            Assert.AreEqual("Cámara", result[1].Title);
        }

        [TestMethod]
        public void AddItemOnCatalog_ShouldThrow_WhenCatalogIsNull()
        {
            var newItem = new Item
            {
                Title = "Mouse",
                Brand = "TechBrand",
                Model = "TB200",
                Description = "Mouse óptico",
                Category = "Periféricos"
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _service.AddItemOnCatalog(null!, newItem, "usuarioTest")
            );
        }

        [TestMethod]
        public void AddItemOnCatalog_ShouldThrow_WhenItemIsNull()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _service.AddItemOnCatalog(_catalogEntity, null!, "usuarioTest")
            );
        }
    }
}