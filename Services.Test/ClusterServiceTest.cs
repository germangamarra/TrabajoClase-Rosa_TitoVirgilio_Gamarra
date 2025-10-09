namespace Services.Test;

using Domain;

[TestClass]
public class ClusterServiceTest
{
    [TestMethod]
    public  void CreateCluster_ShouldAddToRepository()
    {
        // Arrange
        var service = new ClusterService();
        var catalog = new Catalog("Electrónica", "MarcaX");

        // Act
        var cluster = service.CreateCluster(catalog);

        // Assert
        Assert.IsNotNull(cluster);
        Assert.AreEqual(1, service.GetClusters().Count);
        Assert.AreEqual(catalog, cluster.Catalog);
    }
    
    
    
    
    
}