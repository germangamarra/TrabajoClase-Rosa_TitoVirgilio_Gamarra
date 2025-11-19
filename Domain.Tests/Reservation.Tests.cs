
namespace Domain.Tests;

using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;

[TestClass]
public class ReservationTests
{
    private Catalog BuildCatalog()
    {
        return new Catalog("Test catalog", "Test description");
    }

    private Cluster BuildCluster(
        int[] stocks,
        string canonicalTitle = "Notebook HP",
        string canonicalDescription = "Sample description",
        double canonicalPrice = 1000.0,
        string? canonicalImageBase64 = null)
    {
        var catalog = BuildCatalog();
        var cluster = new Cluster(catalog);

        canonicalImageBase64 ??= System.Convert.ToBase64String(new byte[] { 10, 20, 30 });

        foreach (var s in stocks)
        {
            var item = new Item
            {
                Title = canonicalTitle,
                Description = canonicalDescription,
                Catalog = catalog,
                Price = canonicalPrice,
                Stock = s,
                Image = canonicalImageBase64
            };
            catalog.AddItem(item);
            cluster.ClusterItems.Add(item);
        }

        cluster.CanonicalItem = cluster.ClusterItems.First();
        return cluster;
    }

    [TestMethod]
    public void CreateReservation_WithValidClusterAndQuantity_ComputesRemainingStockAndCopiesCanonicalData()
    {
        var canonicalTitle = "Notebook HP";
        var canonicalDescription = "HP Envy 15.6 sample description";
        var canonicalPrice = 1500.0;
        var canonicalImageBase64 = Convert.ToBase64String(new byte[] { 10, 20, 30 });

        var cluster = BuildCluster(
            new[] { 3, 7 },
            canonicalTitle,
            canonicalDescription,
            canonicalPrice,
            canonicalImageBase64
        );

        var quantityToReserve = 5;

        var reserva = Reservation.Create(cluster, quantityToReserve);

        Assert.AreEqual(quantityToReserve, reserva.QuantityToReserve);
        Assert.AreEqual(canonicalTitle, reserva.CanonicalTitle);
        Assert.AreEqual(canonicalImageBase64, reserva.CanonicalImage);
        Assert.AreEqual(canonicalPrice, reserva.CanonicalPrice);

        // stock después del consumo: (3+7) - 5 = 5
        Assert.AreEqual(5, reserva.ClusterTotalStock);

        // el cluster también debe haber sido actualizado
        Assert.AreEqual(5, cluster.StockTotal);
    }

    
    [TestMethod]
    public void CreateReservation_WithNonPositiveQuantity_ThrowsArgumentException()
    {
        var cluster = BuildCluster(new[] { 3, 7 });
        
        Assert.ThrowsException<ArgumentException>(
            () => Reservation.Create(cluster, 0),
            "Creating a reservation with quantity 0 should not be allowed.");

        Assert.ThrowsException<ArgumentException>(
            () => Reservation.Create(cluster, -1),
            "Creating a reservation with a negative quantity should not be allowed.");
    }
    
    [TestMethod]
    public void CreateReservation_WithQuantityGreaterThanTotalStock_ThrowsArgumentException()
    {
        var cluster = BuildCluster(new[] { 3, 2 }); 
        var quantityToReserve = 6;
        
        Assert.ThrowsException<ArgumentException>(
            () => Reservation.Create(cluster, quantityToReserve),
            "Creating a reservation with quantity greater than total cluster stock should not be allowed.");
    }
    [TestMethod]
    public void CreateReservation_ExposesAllRelevantInformation()
    {
        var stocks = new[] { 3, 7 }; // total = 10
        var canonicalTitle = "Notebook Dell";
        var canonicalDescription = "Dell XPS sample description";
        var canonicalPrice = 2000.0;
        var canonicalImageBase64 = Convert.ToBase64String(new byte[] { 5, 6, 7 });

        var cluster = BuildCluster(
            stocks,
            canonicalTitle,
            canonicalDescription,
            canonicalPrice,
            canonicalImageBase64
        );

        var quantityToReserve = 4;

        var reserva = Reservation.Create(cluster, quantityToReserve);

        Assert.AreSame(cluster, reserva.Cluster);

        Assert.AreEqual(canonicalTitle, reserva.CanonicalTitle);
        Assert.AreEqual(canonicalImageBase64, reserva.CanonicalImage);
        Assert.AreEqual(canonicalPrice, reserva.CanonicalPrice);

        Assert.AreEqual(quantityToReserve, reserva.QuantityToReserve);
        
        Assert.AreEqual(6, reserva.ClusterTotalStock,
            "ClusterTotalStock should reflect remaining stock after reservation.");

        Assert.AreEqual(6, cluster.StockTotal,
            "Cluster.StockTotal should also be updated to remaining stock.");
    }

}
    
