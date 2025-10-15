
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;
using Repository;
using Services.DTOs;
using Domain;
using System.Collections.Generic;

namespace Services.Test
{
    [TestClass]
    public class CatalogServiceTest
    {
        private CatalogRepository _repo;
        private CatalogService _service;

        [TestInitialize]
        public void Setup()
        {
            _repo = new CatalogRepository();
            var auditService = new AuditService();
            var sessionManager = new SessionManager();
            _service = new CatalogService(_repo, auditService, sessionManager);
        }

        [TestMethod]
        public void CreateCatalog_ShouldAddCatalogSuccessfully()
        {
            // Arrange
            string title = "Electrónica";
            string description = "Catálogo de productos tecnológicos";

            // Act
            bool created = _service.CreateCatalog(title, description);
            var catalog = _repo.FindByTitle(title);

            // Assert
            Assert.IsTrue(created);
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
            bool created = _service.CreateCatalog(title, "Otro desc");

            // Assert
            Assert.IsFalse(created);
        }

        [TestMethod]
        public void GetAllCatalogs_ShouldReturnDtos()
        {
            // Arrange
            _service.CreateCatalog("A", "Cat A");
            _service.CreateCatalog("B", "Cat B");

            // Act
            var result = _service.GetAllCatalogs();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("A", result[0].Title);
            Assert.AreEqual("B", result[1].Title);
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
            var catalogEntity = _repo.FindByTitle(title);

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
            Assert.IsNotNull(_repo.FindByTitle(title));

            // Act
            _service.DeleteCatalog(title);

            // Assert
            Assert.IsNull(_repo.FindByTitle(title));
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
            var catalogEntity = _repo.FindByTitle(title);
            var catalogDto = new CatalogDTO { Title = title, Description = "Desc" };

            // Act
            var items = _service.GetAllItemsFromCatalog(catalogEntity);

            // Assert
            Assert.AreEqual(1, items.Count);
            Assert.AreEqual("Tablet", items[0].Title);
        }
    }
}
