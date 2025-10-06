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
   
    [TestMethod]
    public void AddCatalog_ShouldAddCatalogSuccessfully()
    {
      
        var catalogRepository = new CatalogRepository();
        var catalogService = new CatalogService(catalogRepository);
        string title = "Catalog nameCatalog";
        string description = "This is a new catalog description.";

     
        catalogService.CreateCatalog(title, description);
        var addedCatalog = catalogRepository.FindByTitle(title);

       
        Assert.IsNotNull(addedCatalog);
        Assert.AreEqual(title, addedCatalog.Title);
        Assert.AreEqual(description, addedCatalog.Description);
    }

    [TestMethod]
    public void CreateCatalog_WhenValidParameters_ShouldAddCatalog()
    {
        // Arrange
        var catalogRepository = new CatalogRepository();
        var catalogService = new CatalogService(catalogRepository);
        string title = "New Catalog";
        string description = "Catalog Description";

        // Act
        catalogService.CreateCatalog(title, description);
        var createdCatalog = catalogRepository.FindByTitle(title);

        // Assert
        Assert.IsNotNull(createdCatalog);
        Assert.AreEqual(title, createdCatalog.Title);
        Assert.AreEqual(description, createdCatalog.Description);
    }

    [TestMethod]
    public void UpdateCatalog_ShouldUpdateCatalogSuccessfully()
    {
        var catalogRepository = new CatalogRepository();
        var catalogService = new CatalogService(catalogRepository);
        string title = "Old Catalog";
        string description = "Old Description";

        catalogService.CreateCatalog(title, description);
        var catalogToUpdate = catalogRepository.FindByTitle(title);

        // Update the catalog's title and description
        string newTitle = "Updated Catalog";
        string newDescription = "Updated Description";
        catalogToUpdate.Title = newTitle;
        catalogToUpdate.Description = newDescription;

        // Assert
        Assert.IsNotNull(catalogToUpdate);
        Assert.AreEqual(newTitle, catalogToUpdate.Title);
        Assert.AreEqual(newDescription, catalogToUpdate.Description);
    }
  [TestMethod]
    public void CreateCatalog_WithEmptyTitle_ShouldThrowException()
    {
        // Arrange
        var catalogRepository = new CatalogRepository();
        var catalogService = new CatalogService(catalogRepository);
        string emptyTitle = "";
        string description = "Valid Description";

        // Act & Assert
        var exception = Assert.ThrowsException<ArgumentException>(() =>
            catalogService.CreateCatalog(emptyTitle, description)
        );
        Assert.AreEqual("El título no puede estar vacío.", exception.Message);
    }
    
}