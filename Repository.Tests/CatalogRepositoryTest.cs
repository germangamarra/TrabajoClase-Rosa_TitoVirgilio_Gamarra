using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;   

namespace Repository.Tests;
using Repository;



[TestClass]
public class CatalogRepositoryTest
{
    [TestMethod]
   
        public void Catalog_ShouldAddCorrectly()
        {
            var repo = new CatalogRepository();
            var catalog = new Catalog(
                "Catalogo1",
                "Descripcion del catalogo 1"
            );
            repo.Add(catalog);
            Assert.IsTrue(repo.GetCatalog().Contains(catalog));
        }

        [TestMethod]
        public void CatalogFind_ShouldReturnCorrectCatalog()
        {
            var repo = new CatalogRepository();
            var catalog = new Catalog(
                "Catalogo1",
                "Descripcion del catalogo 1"
            );
            repo.Add(catalog);
            var foundCatalog = repo.FindByTitle("Catalogo1");
            Assert.IsNotNull(foundCatalog);
            Assert.AreEqual(catalog.Title, foundCatalog.Title);
            Assert.AreEqual(catalog.Description, foundCatalog.Description);
        }

  


    }
