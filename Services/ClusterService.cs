using Domain;
using Repository;
namespace Services;

public class ClusterService
{



    public ClusterService()
    {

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
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));
        if (catalog.Clusters.Contains(cluster))
            throw new InvalidOperationException("El clúster ya existe en este catálogo.");

        catalog.Clusters.Add(cluster);
    }
    
 
    public void RemoveCluster(Catalog catalog, Cluster cluster)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));
        if (cluster == null)
            throw new ArgumentNullException(nameof(cluster));

        catalog.Clusters.Remove(cluster);
    }
    
   

    public List<Cluster> GetClusters(Catalog catalog)
    {
        if (catalog == null)
            throw new ArgumentNullException(nameof(catalog));

        return catalog.Clusters;
    }

    public Cluster MergeClusters(Cluster clusterA, Cluster clusterB)
    {
        if (clusterA == null || clusterB == null)
            throw new ArgumentNullException("Los clústeres no pueden ser nulos.");
    
        if (clusterA == clusterB)
            throw new ArgumentException("No se pueden fusionar el mismo clúster.");

        if (clusterA.Catalog != clusterB.Catalog)
            throw new InvalidOperationException("No se pueden fusionar clústeres de diferentes catálogos.");

        var catalog = clusterA.Catalog;

        // Fusión a nivel de dominio
        var mergedCluster = Cluster.MergeWith(clusterA, clusterB);

        // Actualiza la lista de clústeres en el catálogo
        catalog.Clusters.Remove(clusterB);

        return mergedCluster;
    }
    
}