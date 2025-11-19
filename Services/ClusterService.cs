using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class ClusterService
{
    
    
    private readonly SessionManager _sessionManager;
    private readonly CatalogRepository _catalogRepo;
   
    public ClusterService(CatalogRepository catalogRepo)
    {
        _catalogRepo = catalogRepo ?? throw new ArgumentNullException(nameof(catalogRepo));
    }


    public void MergeMember(ClusterDTO clusterDto)
    {
        if (clusterDto?._canonical == null)
            throw new ArgumentNullException(nameof(clusterDto));

        var cluster = _catalogRepo.FindClusterByCanonicalItemId(clusterDto._canonical.id)
                      ?? throw new ArgumentException("No se encontró el clúster por Id canónico.");

        cluster.CanonicalItem = cluster
            .ClusterItems
            .OrderByDescending(i => i.Description?.Length ?? 0)
            .ThenByDescending(i => i.Title?.Length ?? 0)
            .ThenBy(i => i.Id)
            .FirstOrDefault();

        cluster.MergeCanonicalFields();

        _catalogRepo.SaveChanges();
    }

    
    public Cluster CreateCluster(CatalogDTO catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog), "El catálogo no puede ser nulo.");
        Catalog c = _catalogRepo.FindByTitle(catalog.Title);
        var cluster = new Cluster(c);
        c.Clusters.Add(cluster);
        _catalogRepo.Update(c); 
        
        return cluster;
    }

    
    public void AddCluster(CatalogDTO catalog, ClusterDTO cluster)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));
        if (catalog.Clusters.Contains(cluster))
            throw new InvalidOperationException("El clúster ya existe en este catálogo.");
        Cluster clus = _catalogRepo.FindClusterByCanonicalItemId(cluster._canonical.id);
        Catalog c = _catalogRepo.FindByTitle(catalog.Title);
        c.Clusters.Add(clus);
        _catalogRepo.Update(c); 
    }
    
 
    public void RemoveCluster(CatalogDTO catalog, ClusterDTO cluster)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));

       
        Catalog c = _catalogRepo.FindByTitle(catalog.Title)
                    ?? throw new ArgumentException("Catálogo no encontrado.");

        
        Cluster clus = _catalogRepo.FindClusterByCanonicalItemId(cluster._canonical?.id ?? -1)
                       ?? c.Clusters.FirstOrDefault();

        if (clus == null)
            throw new ArgumentException("No se encontró el clúster a eliminar.");
        
        c.Clusters.Remove(clus);
        _catalogRepo.SaveChanges();
    }
   

    public List<ClusterDTO> GetClusters(CatalogDTO catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));

        return catalog.Clusters;
    }
             

   public void AddItemToDuplicateCluster(
    ItemDTO itemA,
    ItemDTO itemB,
    CatalogDTO catalog,
    int umbralMin,
    int umbralMax,
    double PriceCanon,
    string? image, string userId)
{
  
    Catalog c = _catalogRepo.FindByTitle(catalog.Title);
    Item itemAEntity = c.Items.FirstOrDefault(i => i.Id == itemA.id);
    Item itemBEntity = c.Items.FirstOrDefault(i => i.Id == itemB.id);
        
    if (itemAEntity == null || itemBEntity == null)
        throw new ArgumentException("Uno o ambos ítems no existen en el catálogo.");

  
    var existingCluster = c.Clusters.FirstOrDefault(cl => cl.ClusterItems.Contains(itemAEntity));

    if (existingCluster != null)
    {
    
        existingCluster.AddItemToCluster(itemBEntity, existingCluster);
        itemAEntity.InCluster = true;
        itemBEntity.InCluster = true;
        
        if (existingCluster.CanonicalItem == itemAEntity)
        {
            itemBEntity.NonCanon = true;
            itemAEntity.NonCanon = false;
        }
        else
        {
            itemBEntity.NonCanon = false;
            itemAEntity.NonCanon = true;
        }

        if (!string.IsNullOrEmpty(image))
        {
            var cleanImage = image;
            if (image.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                var idx = image.IndexOf("base64,", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0 && idx + 7 < image.Length)
                    cleanImage = image[(idx + 7)..];
            }

            existingCluster.CanonicalItem.Image = cleanImage;
        }

        AddUmbralToCluster(existingCluster, umbralMin, umbralMax);
        AddPriceToCanonicalItem(existingCluster, PriceCanon);
        UpdateStockTotal(existingCluster);

        _catalogRepo.SaveChanges();
    }
    else
    {
     
        var newCluster = new Cluster(c);

        itemAEntity.InCluster = true;
        
        itemBEntity.InCluster = true;
        
        newCluster.OwnerUserID = userId;
        
        newCluster.AddItemToCluster(itemAEntity, newCluster);
        newCluster.AddItemToCluster(itemBEntity, newCluster);

        
        newCluster.CanonicalItem = newCluster
            .ClusterItems
            .OrderByDescending(i => i.Description?.Length ?? 0)
            .ThenByDescending(i => i.Title?.Length ?? 0)
            .ThenBy(i => i.Id)
            .First();

   
        if (newCluster.CanonicalItem == itemAEntity)
        {
            itemBEntity.NonCanon = true;
            itemAEntity.NonCanon = false;
        }
        else
        {
            itemBEntity.NonCanon = false;
            itemAEntity.NonCanon = true;
        }

        if (!string.IsNullOrEmpty(image))
        {
            var cleanImage = image;
            if (image.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                var idx = image.IndexOf("base64,", StringComparison.OrdinalIgnoreCase);
                if (idx >= 0 && idx + 7 < image.Length)
                    cleanImage = image[(idx + 7)..];
            }

            newCluster.CanonicalItem.Image = cleanImage;
        }

        AddUmbralToCluster(newCluster, umbralMin,umbralMax);
        AddPriceToCanonicalItem(newCluster, PriceCanon);
        UpdateStockTotal(newCluster);

        c.Clusters.Add(newCluster);
        _catalogRepo.SaveChanges();
    }
}

    
    public void UpdateStockTotal(Cluster cluster)
    {
        int newStock = 0;
        foreach (Item item in cluster.ClusterItems)
        {
            newStock += item.Stock;
        }
        cluster.StockTotal = newStock;
        _catalogRepo.SaveChanges();
    }

    public void AddUmbralToCluster(Cluster cluster, int umbralMin,int UmbralMax=100)
    {
        if (umbralMin < 0 || UmbralMax < 0)
            throw new ArgumentException("El umbral no puede ser negativo.");
        if (umbralMin > UmbralMax)
            throw new ArgumentException("El umbral mínimo no puede ser mayor que el máximo.");
        cluster.UmbralCluster = umbralMin;
        cluster.UmbralMaxCluster = UmbralMax;
        _catalogRepo.SaveChanges();
    }
    

    public void AddPriceToCanonicalItem(Cluster cluster, double PriceCanon)
    {
        cluster.CanonicalItem.Price = PriceCanon;
     
        _catalogRepo.SaveChanges();
    }
}

