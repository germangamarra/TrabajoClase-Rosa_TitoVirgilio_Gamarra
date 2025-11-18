using System;
using System.Linq;

namespace Domain
{
    public class Reservation
    {
        public int Id { get; set; }

        public int ClusterId { get; set; }
        public Cluster Cluster { get; set; } = null!;

        public string CanonicalTitle { get; set; } = string.Empty;
        public string? CanonicalImage { get; set; }
        public double CanonicalPrice { get; set; }
        public int QuantityToReserve { get; set; }
        public int ClusterTotalStock { get; set; }

   
        protected Reservation()
        {
        }

        private Reservation(
            Cluster cluster,
            string canonicalTitle,
            string? canonicalImage,
            double canonicalPrice,
            int quantityToReserve,
            int clusterTotalStock)
        {
            Cluster = cluster;
            ClusterId = cluster.Id;

            CanonicalTitle = canonicalTitle;
            CanonicalImage = canonicalImage;
            CanonicalPrice = canonicalPrice;
            QuantityToReserve = quantityToReserve;
            ClusterTotalStock = clusterTotalStock;
        }

        public static Reservation Create(Cluster cluster, int quantityToReserve)
        {
            ValidateClusterNotNull(cluster);
            ValidateQuantityPositive(quantityToReserve);
            ValidateClusterHasItems(cluster);

            int totalStock = CalculateTotalClusterStock(cluster);
            ValidateClusterTotalStockNonNegative(totalStock);
            ValidateQuantityWithinTotalStock(quantityToReserve, totalStock);
            
            ConsumeStockFromCluster(cluster, quantityToReserve);

            totalStock = cluster.ClusterItems.Sum(i => i.Stock);
            Item canonicalItem = GetCanonicalItem(cluster);

            string canonicalTitle = canonicalItem.Title;
            string? canonicalImage = canonicalItem.Image;
            double canonicalPrice = canonicalItem.Price;

            cluster.StockTotal = totalStock;

            return new Reservation(
                cluster,
                canonicalTitle,
                canonicalImage,
                canonicalPrice,
                quantityToReserve,
                totalStock);
        }

     

        private static void ValidateClusterNotNull(Cluster cluster)
        {
            if (cluster == null)
            {
                throw new ArgumentNullException(nameof(cluster), "Cluster is required.");
            }
        }

        private static void ValidateQuantityPositive(int quantityToReserve)
        {
            if (quantityToReserve <= 0)
            {
                throw new ArgumentException(
                    "Quantity to reserve must be greater than zero.",
                    nameof(quantityToReserve));
            }
        }

        private static void ValidateClusterHasItems(Cluster cluster)
        {
            if (cluster.ClusterItems == null || !cluster.ClusterItems.Any())
            {
                throw new ArgumentException(
                    "Cluster must have items to create a reservation.",
                    nameof(cluster));
            }
        }

        private static int CalculateTotalClusterStock(Cluster cluster)
        {
            return cluster.ClusterItems.Sum(item => item.Stock);
        }

        private static void ValidateClusterTotalStockNonNegative(int totalStock)
        {
            if (totalStock < 0)
            {
                throw new ArgumentException("Cluster total stock cannot be negative.");
            }
        }

        private static void ValidateQuantityWithinTotalStock(int quantityToReserve, int totalStock)
        {
            if (quantityToReserve > totalStock)
            {
                throw new ArgumentException(
                    "Quantity to reserve cannot exceed cluster total stock.",
                    nameof(quantityToReserve));
            }
        }

        private static Item GetCanonicalItem(Cluster cluster)
        {
            if (cluster.CanonicalItem != null)
            {
                return cluster.CanonicalItem;
            }

            Item? firstItem = cluster.ClusterItems.FirstOrDefault();
            if (firstItem == null)
            {
                throw new ArgumentException(
                    "Cluster does not have a canonical item and has no items.");
            }

            return firstItem;
        }
        
        private static void ConsumeStockFromCluster(Cluster cluster, int quantityToReserve)
        {
            var itemsOrdered = cluster.ClusterItems
                .OrderBy(i => i.Stock)
                .ToList();

            int remaining = quantityToReserve;

            foreach (var item in itemsOrdered)
            {
                if (remaining <= 0) break;

                int toTake = Math.Min(item.Stock, remaining);

                item.Stock -= toTake;  
                remaining -= toTake;
            }

            if (remaining > 0)
            {
                throw new InvalidOperationException(
                    "Unexpected error: cluster should have enough stock but consumption failed.");
            }
            
            cluster.StockTotal = cluster.ClusterItems.Sum(i => i.Stock);
        }
    }
}
