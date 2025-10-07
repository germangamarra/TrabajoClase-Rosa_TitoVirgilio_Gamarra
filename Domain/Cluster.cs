namespace Domain;

public class Cluster
{
    public List<Item> ItemsCluster { get; }
    public Catalog Catalog { get; set; }

 
    public Cluster(Catalog catalog){
        ItemsCluster = new List<Item>();
        Catalog = catalog;
    }
}
