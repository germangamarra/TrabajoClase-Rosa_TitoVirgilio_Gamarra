using Domain;
using Repository;
using Services.DTOs;
using System.Linq;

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

        // Ubicamos el cluster por el id del canónico; si por cualquier razón no lo tuviera,
        // el repo ya tiene fallback por pertenencia del ítem (FindClusterByCanonicalItemId revisa también ClusterItems).
        var clus = _catalogRepo.FindClusterByCanonicalItemId(clusterDto._canonical.id)
                   ?? throw new ArgumentException("No se encontró el clúster por Id canónico.");

        // Buscar el miembro dentro del cluster
        var member = clus.ClusterItems.FirstOrDefault(i => i.Id == memberDto.id)
                     ?? throw new ArgumentException("El ítem miembro no está en el clúster.");

        // Si te pasan el propio canónico como "member", no hacemos nada/lanza (elegí la política)
        if (clus.CanonicalItem != null && clus.CanonicalItem.Id == member.Id)
            throw new InvalidOperationException("No se puede fusionar el canónico consigo mismo.");

        // “Fusionar” significa: remover el duplicado y mantener un único canónico
        // (la clase Domain.Cluster debería recalcular el canónico en RemoveItemFromCluster;
        // si no lo hace, agregalo ahí).
        clus.RemoveItemFromCluster(member);
    }
    
    public Cluster CreateCluster(CatalogDTO catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog), "El catálogo no puede ser nulo.");
        Catalog c = _catalogRepo.FindByTitle(catalog.Title);
        var cluster = new Cluster(c);
        c.Clusters.Add(cluster);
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
    }
    
 
    public void RemoveCluster(CatalogDTO catalog, ClusterDTO cluster)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));

        // Buscar el catálogo en el repositorio
        Catalog c = _catalogRepo.FindByTitle(catalog.Title)
                    ?? throw new ArgumentException("Catálogo no encontrado.");

        // 🔹 Buscar el cluster por ID del canónico o, si no tiene, eliminar cualquiera
        Cluster clus = _catalogRepo.FindClusterByCanonicalItemId(cluster._canonical?.id ?? -1)
                       ?? c.Clusters.FirstOrDefault();

        if (clus == null)
            throw new ArgumentException("No se encontró el clúster a eliminar.");

        // 🔹 Eliminar el cluster encontrado
        c.Clusters.Remove(clus);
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
            },
            _catalog = new CatalogDTO
            {
                Title = mergedCluster.Catalog.Title,
                Description = mergedCluster.Catalog.Description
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
            _auditService.Registrar(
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
            _auditService.Registrar(
                currentUser,
                "Cluster eliminado",
                $"Cluster eliminado automáticamente del catálogo '{catalog.Title}' al quedar con {cluster.ClusterItems.Count} ítem(s). Canonical: '{cluster.CanonicalItem?.Title ?? "N/A"}'"
            );
        }
        else
        {
            _auditService.Registrar(
                currentUser,
                "Ítem eliminado de cluster",
                $"Ítem '{itemToRemove.Title}' (Id:{itemToRemove.Id}) eliminado del cluster en catálogo '{catalog.Title}'. Quedan {cluster.ClusterItems.Count} ítems."
            );
        }
    }

}