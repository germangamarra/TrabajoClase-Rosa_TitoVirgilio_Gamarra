using Domain;
using Repository;
namespace Services;

public class ClusterService
{
    private List<Cluster> _clusters;

    

    public ClusterService()
    {
        _clusters = new List<Cluster>();
    }
    
    
    
    public void MergeMember(Cluster cluster, Item member)
    {
        cluster.CanonicalItem.Title += " / " + member.Title;
        cluster.ClusterItems.Remove(member);
    }
    
    public void AddCluster(Cluster cluster)
    {
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster), "El clúster no puede ser nulo.");
        if (_clusters.Contains(cluster))
            throw new InvalidOperationException("El clúster ya existe en el servicio.");
        _clusters.Add(cluster);
    }
    
 
    public void RemoveCluster(Cluster cluster)
    {
        if (!_clusters.Contains(cluster))
            throw new ArgumentException("El clúster no existe en el servicio.");
        _clusters.Remove(cluster);
    }
    public void UpdateCluster(Cluster cluster, Item newItem)
    {
        if (!_clusters.Contains(cluster))
            throw new ArgumentException("El clúster no existe en el servicio.");
        if (newItem == null)
            throw new ArgumentNullException(nameof(newItem), "El ítem no puede ser nulo.");
        if (cluster.ClusterItems.Contains(newItem))
            throw new InvalidOperationException("El ítem ya está en el clúster.");
        cluster.AddItemToCluster(newItem);
    }
    
    public Cluster CreateCluster(Catalog catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog), "El catálogo no puede ser nulo.");
        var cluster = new Cluster(catalog);
        AddCluster(cluster);
        return cluster;
    }
        
    public List<Cluster> GetClusters()
    {
        return _clusters;
    }

    public Cluster MergeClusters(Cluster clusterA, Cluster clusterB)
    {
        if (clusterA == null || clusterB == null)
            throw new ArgumentNullException("Los clústeres no pueden ser nulos.");
    
        if (clusterA == clusterB)
            throw new ArgumentException("No se pueden fusionar el mismo clúster.");

        if (clusterA.Catalog != clusterB.Catalog)
            throw new InvalidOperationException("No se pueden fusionar clústeres de diferentes catálogos.");

        // Fusión de dominio
        var mergedCluster = Cluster.MergeWith(clusterA, clusterB);

        // Actualiza la lista interna de clusters
        RemoveCluster(clusterB);
    
        // Si querés reemplazar clusterA por el resultado fusionado (por claridad)
        _clusters.Remove(clusterA);
        _clusters.Add(mergedCluster);

        return mergedCluster;
    }
    
}