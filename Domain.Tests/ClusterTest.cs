namespace Domain.Tests;
using Domain;

[TestClass]
public class ClusterTest
{
    private Catalog _catalog;
    private Item _item1;
    private Item _item2;
    private Item _item3;
    
    
    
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
        cluster.AddItem(_item1);

        Assert.AreEqual(1, cluster.ClusterItems.Count);
        Assert.AreEqual(_item1, cluster.ClusterItems.First());
    }
    
    
}