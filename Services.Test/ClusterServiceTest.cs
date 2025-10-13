namespace Services.Test;

using Domain;
[TestClass]
public class ClusterServiceTest
{
    private ClusterService _service;
    private Catalog _catalog;

    [TestInitialize]
    public void Setup()
    {
        _catalog = new Catalog("Electrónica", "MarcaX");
        _service = new ClusterService();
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
    public void MergeMember_ShouldMergeTitlesAndRemoveMember()
    {
        var cluster = new Cluster(_catalog);

        var canonicalItem = new Item
        {
            Title = "Laptop",
            Brand = "TechBrand",
            Model = "TB1000",
            Description = "Laptop de alta gama",
            Category = "Computadoras",
            Catalog = _catalog
        };

        var memberItem = new Item
        {
            Title = "pc",
            Brand = "TechBrand",
            Model = "10202",
            Description = "pc increible",
            Category = "laptops",
            Catalog = _catalog
        };

        cluster.CanonicalItem = canonicalItem;
        cluster.AddItemToCluster(memberItem , cluster);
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