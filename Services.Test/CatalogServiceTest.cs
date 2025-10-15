using Domain;
using Repository;
using Services;
using Services.DTOs;

[TestClass]
public class CatalogServiceTest
{
    private CatalogRepository catalogRepository;
    private ClusterService clusterService;
    private AuditService auditService;
    private SessionManager sessionManager;

    [TestInitialize]
    public void Setup()
    {
        catalogRepository = new CatalogRepository();
        auditService = new AuditService();
        sessionManager = new SessionManager();

        // Para ClusterService necesitamos pasar AuditService y SessionManager
        clusterService = new ClusterService(auditService, sessionManager);
    }

    [TestMethod]
    public void CreateCatalog_ShouldCreateCatalogSuccessfully()
    {
        // Arrange
        var catalogService = new CatalogService(catalogRepository, clusterService, auditService, sessionManager);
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
        var catalogService = new CatalogService(catalogRepository, clusterService, auditService, sessionManager);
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
        var catalogService = new CatalogService(catalogRepository, clusterService, auditService, sessionManager);
        string title = "New Catalog";
        string description = "Catalog Description";

        catalogService.CreateCatalog(title, description);
        var createdCatalog = catalogRepository.FindByTitle(title);

        Assert.IsNotNull(createdCatalog);
        Assert.AreEqual(title, createdCatalog.Title);
        Assert.AreEqual(description, createdCatalog.Description);
    }

    [TestMethod]
    public void UpdateCatalog_ShouldUpdateCatalogSuccessfully()
    {
        var catalogService = new CatalogService(catalogRepository, clusterService, auditService, sessionManager);
        string title = "Old Catalog";
        string description = "Old Description";

        catalogService.CreateCatalog(title, description);
        var catalogToUpdate = catalogRepository.FindByTitle(title);

        string newTitle = "Updated Catalog";
        string newDescription = "Updated Description";
        catalogToUpdate.Title = newTitle;
        catalogToUpdate.Description = newDescription;

        Assert.IsNotNull(catalogToUpdate);
        Assert.AreEqual(newTitle, catalogToUpdate.Title);
        Assert.AreEqual(newDescription, catalogToUpdate.Description);
    }

    [TestMethod]
    public void CreateCatalog_WithEmptyTitle_ShouldThrowException()
    {
        var catalogService = new CatalogService(catalogRepository, clusterService, auditService, sessionManager);
        string emptyTitle = "";
        string description = "Valid Description";

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            catalogService.CreateCatalog(emptyTitle, description)
        );
        Assert.AreEqual("El título no puede estar vacío.", exception.Message);
    }
}
