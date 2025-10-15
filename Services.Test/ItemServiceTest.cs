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

        [TestInitialize]
        public void Setup()
        {
            _catalogRepo = new CatalogRepository();
            _service = new ItemService(_catalogRepo);

            _catalogEntity = new Catalog("Catálogo Principal", "Descripción principal");
            _catalogRepo.Add(_catalogEntity);
        }

        [TestMethod]
        public void AddItemOnCatalog_ShouldAddItemSuccessfully()
        {
            // Arrange
            var newItem = new Item
            {
                Title = "Smartwatch",
                Brand = "FitTech",
                Model = "FT100",
                Description = "Reloj inteligente con GPS",
                Category = "Tecnología"
            };

            // Act
            _service.AddItemOnCatalog(_catalogEntity, newItem);

            // Assert
            Assert.AreEqual(1, _catalogEntity.Items.Count);
            Assert.AreEqual("Smartwatch", _catalogEntity.Items[0].Title);
            Assert.AreEqual("FitTech", _catalogEntity.Items[0].Brand);
        }

        [TestMethod]
        public void GetItemById_ShouldReturnCorrectDto()
        {
            // Arrange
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

            // Act
            var dto = _service.GetItemById(catalogDto, 10);

            // Assert
            Assert.IsNotNull(dto);
            Assert.AreEqual("Auriculares", dto.Title);
            Assert.AreEqual("SoundPro", dto.Brand);
            Assert.AreEqual("Audio", dto.Category);
        }

        [TestMethod]
        public void GetAllItems_ShouldReturnAllItemsInCatalog()
        {
            // Arrange
            var item1 = new Item
            {
                Id = 1,
                Title = "Tablet",
                Brand = "TabTech",
                Model = "T100",
                Description = "Tablet con pantalla HD",
                Category = "Tecnología",
                Catalog = _catalogEntity
            };
            var item2 = new Item
            {
                Id = 2,
                Title = "Cámara",
                Brand = "CamPro",
                Model = "C200",
                Description = "Cámara digital",
                Category = "Fotografía",
                Catalog = _catalogEntity
            };

            _catalogEntity.AddItem(item1);
            _catalogEntity.AddItem(item2);

            var catalogDto = new CatalogDTO
            {
                Title = _catalogEntity.Title,
                Description = _catalogEntity.Description,
                Items = new List<ItemDTO>
                {
                    new ItemDTO { id = item1.Id, Title = item1.Title },
                    new ItemDTO { id = item2.Id, Title = item2.Title }
                }
            };

            // Act
            var result = _service.GetAllItems(catalogDto);

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("Tablet", result[0].Title);
            Assert.AreEqual("Cámara", result[1].Title);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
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

            _service.AddItemOnCatalog(null!, newItem);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddItemOnCatalog_ShouldThrow_WhenItemIsNull()
        {
            _service.AddItemOnCatalog(_catalogEntity, null!);
        }
    }
}





    