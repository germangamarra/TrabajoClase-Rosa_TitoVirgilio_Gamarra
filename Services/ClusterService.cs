using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class ClusterService
{
    
    
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;
    private readonly CatalogRepository _catalogRepo;
   
    public ClusterService(CatalogRepository catalogRepo)
    {
        _catalogRepo = catalogRepo ?? throw new ArgumentNullException(nameof(catalogRepo));
    }


    public void MergeMember(ClusterDTO clusterDto, ItemDTO memberDto)
    {
        if (clusterDto?._canonical == null)
            throw new ArgumentNullException(nameof(clusterDto), "El clúster no puede ser nulo.");
        
        var clus = _catalogRepo.FindClusterByCanonicalItemId(clusterDto._canonical.id)
                   ?? throw new ArgumentException("No se encontró el clúster por Id canónico.");

      
        var member = clus.ClusterItems.FirstOrDefault(i => i.Id == memberDto.id)
                     ?? throw new ArgumentException("El ítem miembro no está en el clúster.");

        
        if (clus.CanonicalItem != null && clus.CanonicalItem.Id == member.Id)
            throw new InvalidOperationException("No se puede fusionar el canónico consigo mismo.");

    
        clus.RemoveItemFromCluster(member);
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

    public ClusterDTO MergeClusters(ClusterDTO cA, ClusterDTO cB)
    {
        Cluster clusterA = _catalogRepo.FindClusterByCanonicalItemId(cA._canonical.id);
        Cluster clusterB = _catalogRepo.FindClusterByCanonicalItemId(cB._canonical.id);

        if (clusterA == null || clusterB == null)
            throw new ArgumentNullException("Los clústeres no pueden ser nulos.");
        if (clusterA == clusterB)
            throw new ArgumentException("No se pueden fusionar el mismo clúster.");
        if (clusterA.Catalog != clusterB.Catalog)
            throw new InvalidOperationException("No se pueden fusionar clústeres de diferentes catálogos.");

        var mergedCluster = Cluster.MergeWith(clusterA, clusterB);

        clusterA.Catalog.Clusters.Remove(clusterB);
        _catalogRepo.Update(clusterA.Catalog); 

        return new ClusterDTO
        {
            _canonical = new ItemDTO
            {
                id = mergedCluster.CanonicalItem.Id,
                Title = mergedCluster.CanonicalItem.Title,
                Brand = mergedCluster.CanonicalItem.Brand,
                Model = mergedCluster.CanonicalItem.Model,
                Description = mergedCluster.CanonicalItem.Description,
                Category = mergedCluster.CanonicalItem.Category
            }
        };
    }

    public void RemoveItemFromCluster(ItemDTO i)
    {
        
        Catalog catalog = _catalogRepo.GetCatalog().FirstOrDefault(c => c.Items.Any(it => it.Id == i.id));
        Item itemToRemove = catalog.GetItemById(i.id);
        if (itemToRemove == null)
            throw new ArgumentNullException(nameof(itemToRemove));

        if (catalog == null)
        {
            _auditService.Register(
                _sessionManager.GetCurrentUserName(),
                "RemoveItemFromCluster - sin catálogo",
                $"Intento de remover ítem {itemToRemove.Id} que no pertenece a ningún catálogo"
            );
            return; 
        }

        var cluster = catalog.Clusters.FirstOrDefault(c => c.ClusterItems.Contains(itemToRemove));
        if (cluster == null) return;

        cluster.RemoveItemFromCluster(itemToRemove);

        string currentUser = _sessionManager.GetCurrentUserName();

        if (cluster.ClusterItems.Count <= 1)
        {
            catalog.Clusters.Remove(cluster);
            _auditService.Register(
                currentUser,
                "Cluster eliminado",
                $"Cluster eliminado automáticamente del catálogo '{catalog.Title}' al quedar con {cluster.ClusterItems.Count} ítem(s). Canonical: '{cluster.CanonicalItem?.Title ?? "N/A"}'"
            );
        }
        else
        {
            _auditService.Register(
                currentUser,
                "Ítem eliminado de cluster",
                $"Ítem '{itemToRemove.Title}' (Id:{itemToRemove.Id}) eliminado del cluster en catálogo '{catalog.Title}'. Quedan {cluster.ClusterItems.Count} ítems."
            );
        }

        UpdateStockTotal(cluster);
        _catalogRepo.SaveChanges(); 

    }

    public void AddItemToDuplicateCluster(ItemDTO itemA, ItemDTO itemB, CatalogDTO catalog,int umbral, double PriceCanon,String image)
    {
        Catalog c = _catalogRepo.FindByTitle(catalog.Title);
        Item itemAEntity = c.Items.FirstOrDefault(i => i.Id == itemA.id);
        Item itemBEntity = c.Items.FirstOrDefault(i => i.Id == itemB.id);
        
        if (itemAEntity == null || itemBEntity == null)
        {
            throw new ArgumentException("Uno o ambos ítems no existen en el catálogo.");
        }
        var clusterA = c.Clusters.FirstOrDefault(c => c.ClusterItems.Contains(itemAEntity));
        
        if (clusterA != null)
        {
            clusterA.AddItemToCluster(itemBEntity, clusterA);
            itemAEntity.InCluster = true;
            itemBEntity.InCluster = true;
            if (clusterA.CanonicalItem == itemAEntity)
            {
                itemBEntity.NonCanon = true;
                itemAEntity.NonCanon = false;
            }
            else
            {
                itemBEntity.NonCanon = false;
                itemAEntity.NonCanon = true;
            }
            UpdateStockTotal(clusterA);
            clusterA.CanonicalItem.Image = image;
            AddUmbralToCluster(clusterA, umbral);
            AddPriceToCanonicalItem(clusterA, PriceCanon);
            _catalogRepo.SaveChanges();

        }
        else
        {
            var newCluster = new Cluster(c);
            itemAEntity.InCluster = true;
            itemBEntity.InCluster = true;
            newCluster.AddItemToCluster(itemAEntity, newCluster);
            newCluster.AddItemToCluster(itemBEntity, newCluster);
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

            c.Clusters.Add(newCluster);
            newCluster.CanonicalItem.Image = image;
            AddUmbralToCluster(newCluster, umbral);
            AddPriceToCanonicalItem(newCluster, PriceCanon);
            UpdateStockTotal(newCluster);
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

    public int AddUmbralToCluster(Cluster cluster, int umbral)
    {
        if (umbral < 0)
            throw new ArgumentException("El umbral no puede ser negativo.");
        cluster.UmbralCluster = umbral;
        _catalogRepo.SaveChanges();
        return cluster.UmbralCluster;
    }

    public void AddPriceToCanonicalItem(Cluster cluster, double PriceCanon)
    {
        cluster.CanonicalItem.Price = PriceCanon;
        foreach (Item item in cluster.ClusterItems)
        {
            if (item.Id != cluster.CanonicalItem.Id)
            {
                item.Price = PriceCanon;
            }
        }
        _catalogRepo.SaveChanges();
    }
}