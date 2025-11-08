namespace Domain
{
    public class Cluster(Catalog catalog)
    {
        public int Id { get; set; }

        public List<Item> ClusterItems { get; init; } = new();
        public Catalog Catalog { get; } = catalog;
        public Item? CanonicalItem { get; set; }
        

        protected Cluster() : this(default!)
        {
        }

        private int _stockTotal;

        public int StockTotal
        {
            get => _stockTotal;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El stock total no puede ser negativo.");
                _stockTotal = value;
            }
        }

        private int _umbralCluster;

        public int UmbralCluster { get; set; }


        private Item? CalculateCanonicalItem()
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
            cluster.CanonicalItem = cluster.CalculateCanonicalItem(); 
        }

        public void RemoveItemFromCluster(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (!ClusterItems.Contains(item)) throw new InvalidOperationException("El ítem no está en el clúster.");

            ClusterItems.Remove(item);
            CanonicalItem = CalculateCanonicalItem(); 
        }

        public static Cluster MergeWith(Cluster clusterA, Cluster clusterB)
        {
            foreach (var item in clusterB.ClusterItems)
                if (!clusterA.ClusterItems.Contains(item))
                    clusterA.AddItemToCluster(item, clusterA);

            clusterA.CanonicalItem = clusterA.CalculateCanonicalItem(); // 🔁 actualiza canónico tras la fusión
            return clusterA;
        }
    }
}
