namespace Domain;

public class Cluster
{
    public List<Item> ClusterItems { get; }
    public Catalog Catalog { get; set; }

 
    public Cluster(Catalog catalog){
        ClusterItems = new List<Item>();
        Catalog = catalog;
    }
    
    public void AddItemToCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        if (ClusterItems.Contains(item))
            throw new InvalidOperationException("El ítem ya está en el clúster.");

        ClusterItems.Add(item);
    }
    
    public void RemoveItemFromCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        if (!ClusterItems.Contains(item))
            throw new InvalidOperationException("El ítem no está en el clúster.");

        ClusterItems.Remove(item);
    }
    
}
