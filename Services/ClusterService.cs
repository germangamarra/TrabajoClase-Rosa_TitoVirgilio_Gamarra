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
        if (_clusters == null)
            _clusters = new List<Cluster>();
        _clusters.Add(cluster);
    }
    
 
    public void RemoveCluster(Cluster cluster)
    {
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
    

    
}