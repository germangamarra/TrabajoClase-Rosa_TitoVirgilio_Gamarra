namespace Services.Test;


[TestClass]
public class CatalogServiceTest
{
    [TestMethod]
    public void CreateCatalog_WhenValidCatalog_ShouldAddToRepository()
    {
        var repository = new CatalogRepository();
        var service = new CatalogService(repository);
        string name = "Electronics";

        service.CreateCatalog(name);
            
        var catalogs = service.GetAllCatalogs();
            
        Assert.AreEqual(1, catalogs.Count);
        Assert.AreEqual("Electronics", catalogs[0].Name);
    }
}