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
        private int _UmbralMaxCluster;


        public int UmbralCluster { get; set; }
        public int UmbralMaxCluster { get; set; }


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
           
        }

        public void RemoveItemFromCluster(Item item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (!ClusterItems.Contains(item)) throw new InvalidOperationException("El ítem no está en el clúster.");

            bool wasCanonical = item == CanonicalItem;
            ClusterItems.Remove(item);

            if (wasCanonical)
                CanonicalItem = CalculateCanonicalItem();
        }
        
        public void MergeCanonicalFields(){
         if (CanonicalItem == null || ClusterItems.Count == 0)
             return;

         var canon = CanonicalItem;
         var members = ClusterItems.Where(i => i.Id != canon.Id).ToList();

         // 🔹 Campo: Título
         if (string.IsNullOrWhiteSpace(canon.Title))
         {
             var mejorTitulo = members
                 .Where(i => !string.IsNullOrWhiteSpace(i.Title))
                 .OrderByDescending(i => i.Title!.Length)
                 .Select(i => i.Title)
                 .FirstOrDefault();
             canon.Title = mejorTitulo;
         }

         // 🔹 Campo: Marca
         if (string.IsNullOrWhiteSpace(canon.Brand))
         {
             var mejorMarca = members
                 .Where(i => !string.IsNullOrWhiteSpace(i.Brand))
                 .OrderByDescending(i => i.Brand!.Length)
                 .Select(i => i.Brand)
                 .FirstOrDefault();
             canon.Brand = mejorMarca;
         }

         // 🔹 Campo: Modelo
         if (string.IsNullOrWhiteSpace(canon.Model))
         {
             var mejorModelo = members
                 .Where(i => !string.IsNullOrWhiteSpace(i.Model))
                 .OrderByDescending(i => i.Model!.Length)
                 .Select(i => i.Model)
                 .FirstOrDefault();
             canon.Model = mejorModelo;
         }

         // 🔹 Campo: Descripción
         if (string.IsNullOrWhiteSpace(canon.Description))
         {
             var mejorDescripcion = members
                 .Where(i => !string.IsNullOrWhiteSpace(i.Description))
                 .OrderByDescending(i => i.Description!.Length)
                 .Select(i => i.Description)
                 .FirstOrDefault();
             canon.Description = mejorDescripcion;
         }

         // 🔹 Campo: Categoría
         if (string.IsNullOrWhiteSpace(canon.Category))
         {
             var mejorCategoria = members
                 .Where(i => !string.IsNullOrWhiteSpace(i.Category))
                 .OrderByDescending(i => i.Category!.Length)
                 .Select(i => i.Category)
                 .FirstOrDefault();
             canon.Category = mejorCategoria;
         }

         canon.NonCanon = false;
         foreach (var item in members)
             item.NonCanon = true;
}


    }
    }

