using Domain;
using Services;
using Services.DTOs;

[TestClass]
public class ClusterServiceTest
{
    private ClusterService _service;
    private Catalog _catalog;
    private AuditService _auditService;
    private SessionManager _sessionManager;

    [TestInitialize]
    public void Setup()
    {
        _catalog = new Catalog("Electrónica", "MarcaX");

        // Crear dependencias
        _auditService = new AuditService();
        _sessionManager = new SessionManager();

        // Opcional: loguear un usuario ficticio
        _sessionManager.Login(new UserDTO { Nombre = "Test", Apellido = "User", Email = "test@mail.com", Role = true });

        // Instanciar servicio con las dependencias
        _service = new ClusterService(_auditService, _sessionManager);
    }

    [TestMethod]
    public void CreateCluster_ShouldAddToCatalog()
    {
        // Act
        var cluster = _service.CreateCluster(_catalog);

        // Assert
        Assert.IsNotNull(cluster);
        Assert.AreEqual(1, _catalog.Clusters.Count);
        Assert.AreEqual(_catalog, cluster.Catalog);
    }

    [TestMethod]
    public void AddCluster_ShouldAddClusterManually()
    {
        var cluster = new Cluster(_catalog);

        _service.AddCluster(_catalog, cluster);

        Assert.IsTrue(_catalog.Clusters.Contains(cluster));
    }
    
    [TestMethod]
    public void AddItem_ShouldThrow_WhenItemBelongsToAnotherCatalog()
    {
        // Arrange
        var catalogA = new Catalog("Electrónica", "MarcaX");
        var catalogB = new Catalog("Ropa", "MarcaY");

        var cluster = _service.CreateCluster(catalogA);

        var itemFromOtherCatalog = new Item
        {
            Title = "Camiseta",
            Category = "Ropa",
            Catalog = catalogB
        };

        // Act & Assert
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cluster.AddItemToCluster(itemFromOtherCatalog, cluster));
        Assert.AreEqual("El ítem pertenece a otro catálogo.", ex.Message);
    }

    [TestMethod]
    public void RemoveCluster_ShouldRemoveExistingCluster()
    {
        var cluster = new Cluster(_catalog);
        _service.AddCluster(_catalog, cluster);

        _service.RemoveCluster(_catalog, cluster);

        Assert.AreEqual(0, _catalog.Clusters.Count);
    }

    [TestMethod]
    public void CanonicalItem_ShouldBeItemWithLongestDescription()
    {
        var cluster = new Cluster(_catalog);

        var item1 = new Item { Id = 1, Title = "Corto", Description = "desc corta", Catalog = _catalog };
        var item2 = new Item { Id = 2, Title = "Largo", Description = "descripción mucho más larga", Catalog = _catalog };

        cluster.AddItemToCluster(item1, cluster);
        cluster.AddItemToCluster(item2, cluster);

        Assert.AreEqual(item2, cluster.CanonicalItem);
    }

    
    [TestMethod]
    public void MergeMember_ShouldMergeTitlesAndRemoveMember()
    {
        var cluster = new Cluster(_catalog);

        var canonicalItem = new Item
        {
            Id = 1,
            Title = "Laptop",
            Brand = "TechBrand",
            Model = "TB1000",
            Description = "Laptop de alta gama",
            Category = "Computadoras",
            Catalog = _catalog
        };

        var memberItem = new Item
        {
            Id = 2,
            Title = "pc",
            Brand = "TechBrand",
            Model = "10202",
            Description = "pc increible",
            Category = "laptops",
            Catalog = _catalog
        };

        // Agregamos ambos ítems al clúster
        cluster.AddItemToCluster(canonicalItem, cluster);
        cluster.AddItemToCluster(memberItem, cluster);
        _service.AddCluster(_catalog, cluster);

        // Act
        _service.MergeMember(cluster, memberItem);

        // Assert
        Assert.IsTrue(cluster.CanonicalItem.Title.Contains("Laptop"));
        Assert.IsTrue(cluster.CanonicalItem.Title.Contains("pc"));
        Assert.IsFalse(cluster.ClusterItems.Contains(memberItem));
    }


    [TestMethod]
    public void MergeClusters_ShouldMergeTwoClustersInSameCatalog()
    {
        // Arrange
        var clusterA = _service.CreateCluster(_catalog);
        var clusterB = _service.CreateCluster(_catalog);

        var itemA = new Item { Title = "A", Catalog = _catalog };
        var itemB = new Item { Title = "B", Catalog = _catalog };

        clusterA.AddItemToCluster(itemA, clusterA);
        clusterB.AddItemToCluster(itemB, clusterB);

        // Act
        var merged = _service.MergeClusters(clusterA, clusterB);

        // Assert
        Assert.IsTrue(merged.ClusterItems.Contains(itemA));
        Assert.IsTrue(merged.ClusterItems.Contains(itemB));
        Assert.IsFalse(_catalog.Clusters.Contains(clusterB));
        Assert.IsTrue(_catalog.Clusters.Contains(merged));
    }
}