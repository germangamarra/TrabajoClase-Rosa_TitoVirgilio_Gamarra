using Domain;
using Repository;

namespace Services;

public class ClusterService
{
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;

    public ClusterService(AuditService auditService, SessionManager sessionManager)
    {
        _auditService = auditService ?? throw new ArgumentNullException(nameof(auditService));
        _sessionManager = sessionManager ?? throw new ArgumentNullException(nameof(sessionManager));
    }

    public void MergeMember(Cluster cluster, Item member)
    {
        cluster.CanonicalItem.Title += " / " + member.Title;
        cluster.ClusterItems.Remove(member);
    }

    public Cluster CreateCluster(Catalog catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog), "El catálogo no puede ser nulo.");

        var cluster = new Cluster(catalog);
        catalog.Clusters.Add(cluster);
        return cluster;
    }

    public void AddCluster(Catalog catalog, Cluster cluster)
    {
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        if (cluster == null) throw new ArgumentNullException(nameof(cluster));
        if (catalog.Clusters.Contains(cluster)) throw new InvalidOperationException("El clúster ya existe en este catálogo.");
        catalog.Clusters.Add(cluster);
    }

    public void RemoveCluster(Catalog catalog, Cluster cluster)
    {
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        if (cluster == null) throw new ArgumentNullException(nameof(cluster));
        catalog.Clusters.Remove(cluster);
    }

    public List<Cluster> GetClusters(Catalog catalog)
    {
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));
        return catalog.Clusters;
    }

    public Cluster MergeClusters(Cluster clusterA, Cluster clusterB)
    {
        if (clusterA == null || clusterB == null) throw new ArgumentNullException("Los clústeres no pueden ser nulos.");
        if (clusterA == clusterB) throw new ArgumentException("No se pueden fusionar el mismo clúster.");
        if (clusterA.Catalog != clusterB.Catalog) throw new InvalidOperationException("No se pueden fusionar clústeres de diferentes catálogos.");

        var mergedCluster = Cluster.MergeWith(clusterA, clusterB);
        clusterA.Catalog.Clusters.Remove(clusterB);
        return mergedCluster;
    }

    public void RemoveItemFromCluster(Item itemToRemove)
    {
        if (itemToRemove == null)
            throw new ArgumentNullException(nameof(itemToRemove));

        var catalog = itemToRemove.Catalog;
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