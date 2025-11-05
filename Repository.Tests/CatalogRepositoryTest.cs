using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Repository.Tests.ContextFactory;

namespace Repository.Tests;
using Repository;



[TestClass]
public class CatalogRepositoryTest
{
    private SqlContext sqlContext;
    private CatalogRepository catalogRepository;
 
    [TestInitialize]
    public void Setup()
    {
        sqlContext = SqlContextFactory.CreateInMemoryContext();
        catalogRepository = new CatalogRepository(sqlContext);
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        try { sqlContext.Database.EnsureDeleted(); } catch { }
        sqlContext.Dispose();
        sqlContext = null;
        catalogRepository = null;
    }
    
    [TestMethod]
        public void Catalog_ShouldAddCorrectly()
        {
          var catalog = new Catalog(
              "Catalogo1",
              "Descripcion del catalogo 1"
          );
          catalogRepository.Add(catalog);
          
         
            Assert.AreEqual(1,sqlContext.Catalogs.Count());
        }

        [TestMethod]
        public void CatalogFind_ShouldReturnCorrectCatalog()
        {
            var catalog = new Catalog(
                "Catalogo1",
                "Descripcion del catalogo 1"
            );
            catalogRepository.Add(catalog);
            var foundCatalog = catalogRepository.FindByTitle("Catalogo1");
            Assert.IsNotNull(foundCatalog);
            Assert.AreEqual(catalog.Title, foundCatalog.Title);
            Assert.AreEqual(catalog.Description, foundCatalog.Description);
        }

        [TestMethod]
        public void CatalogFind_ShouldReturnNull_WhenCatalogDoesNotExist()
        {
            var foundCatalog = catalogRepository.FindByTitle("Inexistente");
            Assert.IsNull(foundCatalog);
        }
        
        [TestMethod]
        public void CatalogDelete_ShouldRemoveCatalog()
        {
            var catalog = new Catalog(
                "Catalogo1",
                "Descripcion del catalogo 1"
            );
            catalogRepository.Add(catalog);
            catalogRepository.DeleteCatalog(catalog);
            Assert.IsFalse(catalogRepository.GetCatalog().Contains(catalog));
        }
  


    }
