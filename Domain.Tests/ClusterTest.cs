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
        cluster.AddItemToCluster(_item1, cluster);

        Assert.AreEqual(1, cluster.ClusterItems.Count);
        Assert.AreEqual(_item1, cluster.ClusterItems.First());
    }
    
    [TestMethod]
    public void AddItem_ShouldNotAllowDuplicateItems()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1, cluster);

        var ex = Assert.ThrowsException<InvalidOperationException>(() => cluster.AddItemToCluster(_item1,  cluster ));
        Assert.AreEqual("El ítem ya está en el clúster.", ex.Message);
    }
    
    [TestMethod]
    public void AddItem_ShouldThrowException_WhenItemIsNull()
    {
        var cluster = new Cluster(_catalog);
        var ex = Assert.ThrowsException<ArgumentNullException>(() => cluster.AddItemToCluster(null, cluster));
        StringAssert.StartsWith(ex.Message, "El ítem no puede ser nulo.");
    }
    
    [TestMethod]
    public void RemoveItem_ShouldRemoveItemCorrectly()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1, cluster);
        cluster.RemoveItemFromCluster(_item1);

        Assert.AreEqual(0, cluster.ClusterItems.Count);
    }
    
    [TestMethod]
    public void CanonicalItem_ShouldBeTheOneWithLongestDescription()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1, cluster);
        cluster.AddItemToCluster(_item3, cluster);

        Assert.AreEqual(_item3, cluster.CanonicalItem);
    }


    [TestMethod]
    public void MergeWith_ShouldCombineItemsFromBothClusters()
    {
        {
            var clusterA = new Cluster(_catalog);
            var clusterB = new Cluster(_catalog);

            clusterA.AddItemToCluster(_item1, clusterA);
            clusterA.AddItemToCluster(_item2, clusterA);
            clusterB.AddItemToCluster(_item3, clusterB);

            var merged = Cluster.MergeWith(clusterA, clusterB);

            Assert.AreEqual(3, merged.ClusterItems.Count);
            CollectionAssert.Contains(merged.ClusterItems, _item1);
            CollectionAssert.Contains(merged.ClusterItems, _item2);
            CollectionAssert.Contains(merged.ClusterItems, _item3);
        }
    }
    
    [TestMethod]
    public void MergeWith_ShouldNotDuplicateItemsAlreadyPresent()
    {
        var clusterA = new Cluster(_catalog);
        var clusterB = new Cluster(_catalog);

        clusterA.AddItemToCluster(_item1, clusterA);
        clusterB.AddItemToCluster(_item1,clusterB); 

        var merged = Cluster.MergeWith(clusterA, clusterB);

        Assert.AreEqual(1, merged.ClusterItems.Count);
        CollectionAssert.Contains(merged.ClusterItems, _item1);
    }

    
    [TestMethod]
    public void CanonicalItem_ShouldUpdateWhenAddingLongerDescriptionItem()
    {
        var cluster = new Cluster(_catalog);
        cluster.AddItemToCluster(_item1, cluster); // descripción corta
        var initialCanonical = cluster.CanonicalItem;
    
        cluster.AddItemToCluster(_item3, cluster); // descripción más larga
    
        Assert.AreEqual(_item3, cluster.CanonicalItem);
        Assert.AreNotEqual(initialCanonical, cluster.CanonicalItem);
    }

    [TestMethod]
    public void CanonicalItem_ShouldUseLongestTitleWhenDescriptionsEqual()
    {
        var cluster = new Cluster(_catalog);

        var itemA = new Item { Id = 10, Title = "A", Description = "same length", Catalog = _catalog };
        var itemB = new Item { Id = 11, Title = "LongerTitleHere", Description = "same length", Catalog = _catalog };
    
        cluster.AddItemToCluster(itemA, cluster);
        cluster.AddItemToCluster(itemB, cluster);

        Assert.AreEqual(itemB, cluster.CanonicalItem);
    }
    [TestMethod]
    public void CanonicalItem_ShouldUseLowestIdWhenAllElseEqual()
    {
        var cluster = new Cluster(_catalog);

        var itemA = new Item { Id = 5, Title = "Same", Description = "Same", Catalog = _catalog };
        var itemB = new Item { Id = 7, Title = "Same", Description = "Same", Catalog = _catalog };

        cluster.AddItemToCluster(itemA, cluster);
        cluster.AddItemToCluster(itemB, cluster);

        Assert.AreEqual(itemA, cluster.CanonicalItem);
    }

[TestMethod]
    public void AddItem_ShouldThrowException_WhenItemFromOtherCatalog()
    {
        var cluster = new Cluster(_catalog);
        var otherCatalog = new Catalog("Other", "desc");
        var itemOther = new Item { Id = 99, Title = "Other", Description = "Other", Catalog = otherCatalog };
    
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cluster.AddItemToCluster(itemOther, cluster));
        Assert.AreEqual("El ítem pertenece a otro catálogo.", ex.Message);
    }
    
    [TestMethod]
    public void RemoveItem_ShouldThrowException_WhenItemIsNull()
    {
        var cluster = new Cluster(_catalog);
        var ex = Assert.ThrowsException<ArgumentNullException>(() => cluster.RemoveItemFromCluster(null));
        Assert.AreEqual("item", ex.ParamName);
    }

    
    [TestMethod]
    public void RemoveItem_ShouldThrowException_WhenItemNotInCluster()
    {
        var cluster = new Cluster(_catalog);
        var ex = Assert.ThrowsException<InvalidOperationException>(() => cluster.RemoveItemFromCluster(_item1));
        Assert.AreEqual("El ítem no está en el clúster.", ex.Message);
    }
    
}