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
    
    [TestMethod]
    public void AddCluster_ShouldAddClusterManually()
    {
        var service = new ClusterService();
        var catalog = new Catalog("Prueba", "MarcaY");
        var cluster = new Cluster(catalog);

        service.AddCluster(cluster);

        Assert.IsTrue(service.GetClusters().Contains(cluster));
    }

    
    [TestMethod]
    public void RemoveCluster_ShouldRemoveExistingCluster()
    {
        var service = new ClusterService();
        var cluster = new Cluster(new Catalog("Catálogo", "MarcaZ"));
        service.AddCluster(cluster);

        service.RemoveCluster(cluster);

        Assert.AreEqual(0, service.GetClusters().Count);
    }
    
    [TestMethod]
    public void UpdateCluster_ShouldAddNewItemToCluster()
    {
        // Arrange
        var service = new ClusterService();
        var catalog = new Catalog("Catálogo", "MarcaA");
        var cluster = new Cluster(catalog);
        var item = new Item
        {
            Title = "Laptop",
            Brand = "TechBrand",
            Model = "TB1000",
            Description = "Laptop de alta gama",
            Category = "Computadoras"
        };;

        service.AddCluster(cluster);

        // Act
        service.UpdateCluster(cluster, item);

        // Assert
        Assert.IsTrue(cluster.ClusterItems.Contains(item));
    }
    
    [TestMethod]
    public void MergeMember_ShouldMergeTitlesAndRemoveMember()
    {
        // Arrange
        var service = new ClusterService();
        var catalog = new Catalog("Catálogo", "MarcaB");
        var cluster = new Cluster(catalog);
        var canonicalit = new Item
        {
            Title = "Laptop",
            Brand = "TechBrand",
            Model = "TB1000",
            Description = "Laptop de alta gama",
            Category = "Computadoras"
        };;         var item2 = new Item
        {
            Title = "pc",
            Brand = "TechBrand",
            Model = "10202",
            Description = "pc increible",
            Category = "laptops"
        };;

        cluster.CanonicalItem = canonicalit;
        cluster.AddItemToCluster(item2);

        // Act
        service.MergeMember(cluster, item2);

        // Assert
        Assert.IsTrue(cluster.CanonicalItem.Title.Contains("Laptop"));
        Assert.IsTrue(cluster.CanonicalItem.Title.Contains("pc"));
        Assert.IsFalse(cluster.ClusterItems.Contains(item2));
    }

    
    
    
}