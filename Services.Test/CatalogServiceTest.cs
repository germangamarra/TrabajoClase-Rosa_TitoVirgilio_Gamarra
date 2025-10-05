namespace Services.Test;
using Repository;

[TestClass]
public class CatalogServiceTest
{
    [TestMethod]
    public void CreateCatalog_ShouldCreateCatalogSuccessfully()
    {
        // Arrange
        var catalogRepository = new CatalogRepository();
        var catalogService = new CatalogService(catalogRepository);
        string title = "Sample Catalog";
        string description = "This is a sample catalog description.";

        // Act
        catalogService.CreateCatalog(title, description);
        var createdCatalog = catalogRepository.FindByTitle(title);

        // Assert
        Assert.IsNotNull(createdCatalog);
        Assert.AreEqual(title, createdCatalog.Title);
        Assert.AreEqual(description, createdCatalog.Description);
    }
}