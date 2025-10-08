namespace Domain.Tests;
using Domain;

[TestClass]
public class ClusterTest
{
    private Catalog _catalog;
    private Item _item1;
    private Item _item2;
    private Item _item3;
    
    [TestInitialize]
    public void Setup()
    {
        _catalog = new Catalog("Electronics","dasasd");

        _item1 = new Item { Id = 1, Title = "iPhone", Description = "Apple phone", Brand = "Apple", Model = "14", Category = "Phones", Catalog = _catalog };
        _item2 = new Item { Id = 2, Title = "Samsung Galaxy", Description = "Samsung phone", Brand = "Samsung", Model = "S22", Category = "Phones", Catalog = _catalog };
        _item3 = new Item { Id = 3, Title = "iPhone Pro", Description = "Advanced Apple phone", Brand = "Apple", Model = "14 Pro", Category = "Phones", Catalog = _catalog };
    }
    
    [TestMethod]
    public void Cluster_ShouldInitializeWithCorrectCatalog()
    {
        var cluster = new Cluster(_catalog);
        Assert.AreEqual(_catalog, cluster.Catalog);
        Assert.AreEqual(0, cluster.ClusterItems.Count);
    }
   
    [TestMethod]
    public void AddItem_ShouldAddItemCorrectly()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1);

        Assert.AreEqual(1, cluster.ClusterItems.Count);
        Assert.AreEqual(_item1, cluster.ClusterItems.First());
    }
    
    [TestMethod]
    public void AddItem_ShouldNotAllowDuplicateItems()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => cluster.AddItemToCluster(_item1));
        Assert.AreEqual("El ítem ya está en el clúster.", ex.Message);
    }
    
    [TestMethod]
    public void AddItem_ShouldThrowException_WhenItemIsNull()
    {
        var cluster = new Cluster(_catalog);
        var ex = Assert.ThrowsException<ArgumentNullException>(() => cluster.AddItemToCluster(null));
        Assert.AreEqual("El ítem no puede ser nulo. (Parameter 'item')", ex.Message);
    }
    
    [TestMethod]
    public void RemoveItem_ShouldRemoveItemCorrectly()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1);
        cluster.RemoveItemFromCluster(_item1);

        Assert.AreEqual(0, cluster.ClusterItems.Count);
    }
    
    [TestMethod]
    public void CanonicalItem_ShouldBeTheOneWithLongestDescription()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1);
        cluster.AddItemToCluster(_item3);

        Assert.AreEqual(_item3, cluster.GetCanonicalItem(cluster.ClusterItems));
    }

    [TestMethod]
    public void MergeWith_ShouldCombineItemsFromBothClusters()
    {
        var clusterA = new Cluster(_catalog);
        clusterA.AddItemToCluster(_item1);

        var clusterB = new Cluster(_catalog);
        clusterB.AddItemToCluster(_item2);

        clusterA.MergeWith(clusterB);

        Assert.AreEqual(2, clusterA.ClusterItems.Count);
        Assert.IsTrue(clusterA.ClusterItems.Contains(_item2));
    }
    
    [TestMethod]
    public void MergeWith_ShouldNotMergeClustersFromDifferentCatalogs()
    {
        var otherCatalog = new Catalog("Home","");
        var clusterA = new Cluster(_catalog);
        var clusterB = new Cluster(otherCatalog);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => clusterA.MergeWith(clusterB));
        Assert.AreEqual("No se pueden fusionar clústeres de catálogos distintos.", ex.Message);
    }

    [TestMethod]
    public void GetMergedItem_ShouldUseCanonicalAsBase()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1);
        cluster.AddItemToCluster(_item3);

        var merged = cluster.GetMergedItem();

        Assert.AreEqual(_item3.Id, merged.Id);
        Assert.AreEqual("Apple", merged.Brand);
        Assert.AreEqual("14 Pro", merged.Model);
    }
}