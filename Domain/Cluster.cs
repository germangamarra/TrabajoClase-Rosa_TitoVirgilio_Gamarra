namespace Domain;

public class Cluster
{
    public List<Item> ClusterItems { get; }
    public Catalog Catalog { get; set; }
   
   
    public Item? GetCanonicalItem()
    {
        return _canonicalItem ?? CalcularCanonicalItem();
    }

    public void SetCanonicalItem(Item item)
    {
        _canonicalItem = item;
    }

    private Item? CalcularCanonicalItem()
    {
        return ClusterItems
            .OrderByDescending(i => i.Description?.Length ?? 0)
            .ThenByDescending(i => i.Title?.Length ?? 0)
            .ThenBy(i => i.Id)
            .FirstOrDefault();
    }

    
    private Item _canonicalItem;
    
   
    
    public Item CanonicalItem
    {
        get => _canonicalItem ?? GetCanonicalItem();
        set => _canonicalItem = value;
    }

    public Cluster(Catalog catalog)
    {
        ClusterItems = new List<Item>();
        Catalog = catalog;
        _canonicalItem = null;
    }
    
    public void AddItemToCluster(Item? item, Cluster cluster)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        if (ClusterItems.Contains(item))
            throw new InvalidOperationException("El ítem ya está en el clúster.");
        
        if (item.Catalog != Catalog)
            throw new InvalidOperationException("El ítem pertenece a otro catálogo.");
        
        cluster.ClusterItems.Add(item);
        cluster.CanonicalItem = cluster.GetCanonicalItem();
    }
    
    public void RemoveItemFromCluster(Item item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");

        if (!ClusterItems.Contains(item))
            throw new InvalidOperationException("El ítem no está en el clúster.");

        ClusterItems.Remove(item);
    }

    public void Deletecluster(Cluster cluster)
    {
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster), "El clúster no puede ser nulo.");
        
        ClusterItems.Clear();
        Catalog = null;
        _canonicalItem = null;
    }

    public static Cluster MergeWith(Cluster clusterA, Cluster clusterB)
    {
        foreach (var item in clusterB.ClusterItems)
        {
            if (!clusterA.ClusterItems.Contains(item))
            {
                clusterA.AddItemToCluster(item,  clusterA);
            }
        }
     
        
        return clusterA;
    }
    
    

}
