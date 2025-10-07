namespace Domain;

public class Cluster
{
    public List<Item> ClusterItems { get; }
    public Catalog Catalog { get; set; }

 
    public Cluster(Catalog catalog){
        ClusterItems = new List<Item>();
        Catalog = catalog;
    }
}
