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
    
    public Item? GetCanonicalItem()
    {
        return ClusterItems
            .OrderByDescending(i => i.Description?.Length ?? 0)
            .ThenByDescending(i => i.Title?.Length ?? 0)
            .ThenBy(i => i.Id)
            .FirstOrDefault();
    }
    
    public void MergeWith(Cluster other)
    {
        if (other.Catalog != Catalog)
            throw new InvalidOperationException("No se pueden fusionar clústeres de catálogos distintos.");
        foreach (var item in other.ClusterItems)
        {
            if (!ClusterItems.Contains(item))
                ClusterItems.Add(item);
        }
    }
}
