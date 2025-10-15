namespace Domain
{
    public class Cluster
    {
        public List<Item> ClusterItems { get; }
        public Catalog Catalog { get; set; }

        public Item? CanonicalItem { get; private set; }

        public Cluster(Catalog catalog)
        {
            ClusterItems = new List<Item>();
            Catalog = catalog;
            CanonicalItem = null;
        }

        private Item? CalcularCanonicalItem()
        {
            return ClusterItems
                .OrderByDescending(i => i.Description?.Length ?? 0)
                .ThenByDescending(i => i.Title?.Length ?? 0)
                .ThenBy(i => i.Id)
                .FirstOrDefault();
        }

        public void AddItemToCluster(Item? item, Cluster cluster)
        {
            if (item == null) throw new ArgumentNullException(nameof(item), "El ítem no puede ser nulo.");
            if (ClusterItems.Contains(item)) throw new InvalidOperationException("El ítem ya está en el clúster.");
            if (item.Catalog != Catalog) throw new InvalidOperationException("El ítem pertenece a otro catálogo.");

            cluster.ClusterItems.Add(item);
            cluster.CanonicalItem = cluster.CalcularCanonicalItem(); 
        }

        public void RemoveItemFromCluster(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (!ClusterItems.Contains(item)) throw new InvalidOperationException("El ítem no está en el clúster.");

            ClusterItems.Remove(item);
            CanonicalItem = CalcularCanonicalItem(); // 🔁 actualiza canónico
        }

        public static Cluster MergeWith(Cluster clusterA, Cluster clusterB)
        {
            foreach (var item in clusterB.ClusterItems)
                if (!clusterA.ClusterItems.Contains(item))
                    clusterA.AddItemToCluster(item, clusterA);

            clusterA.CanonicalItem = clusterA.CalcularCanonicalItem(); // 🔁 actualiza canónico tras la fusión
            return clusterA;
        }
    }
}
