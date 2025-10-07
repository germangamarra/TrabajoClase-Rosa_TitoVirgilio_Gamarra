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
    public void Cluster_DeberiaInicializarConCatalogoCorrecto()
    {
        var cluster = new Cluster(_catalog);
        Assert.AreEqual(_catalog, cluster.Catalog);
        Assert.AreEqual(0, cluster.ItemsCluster.Count);
    }
    
    
    
}