namespace Domain;

public class Cluster
{
    public List<Item> ClusterItems { get; }
    public Catalog Catalog { get; set; }
   
   
    public Item? GetCanonicalItem(List<Item> clusterItems)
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
        get => _canonicalItem ?? GetCanonicalItem(ClusterItems);
        set => _canonicalItem = value;
    }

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
    
    public Item GetMergedItem()
    {
        var canonical = GetCanonicalItem(ClusterItems);
        if (canonical == null) return null;

        var merged = new Item
        {
            Id = canonical.Id,
            Catalog = Catalog,
            Title = GetMergedField(i => i.Title),
            Brand = GetMergedField(i => i.Brand),
            Model = GetMergedField(i => i.Model),
            Description = GetMergedField(i => i.Description),
            Category = GetMergedField(i => i.Category)
        };
        return merged;
    }
    
    private string GetMergedField(Func<Item, string> selector)
    {
        var canonicalValue = selector(CanonicalItem);
        if (!string.IsNullOrWhiteSpace(canonicalValue))
            return canonicalValue;
        return ClusterItems
            .Select(selector)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .OrderByDescending(v => v.Length)
            .FirstOrDefault();
    }

    
}
