using System;
using System.Collections.Generic;
using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository;
using Services;

namespace Services.Tests
{
    [TestClass]
    public class ReservationServiceTests
    {
        private ReservationService _reservationService;
        private FakeReservationRepository _fakeReservationRepository;

        [TestInitialize]
        public void SetUp()
        {
            _fakeReservationRepository = new FakeReservationRepository();
            _reservationService = new ReservationService(_fakeReservationRepository);
        }

        private Catalog BuildCatalog()
        {
            Catalog catalog = new Catalog("Test catalog", "Test description");
            return catalog;
        }

        private Cluster BuildClusterWithTwoItems()
        {
            Catalog catalog = BuildCatalog();
            Cluster cluster = new Cluster(catalog);
            cluster.Id = 1;

            string imageBase64 = Convert.ToBase64String(new byte[] { 1, 2, 3 });

            Item item1 = new Item
            {
                Title = "Notebook HP",
                Description = "Description 1",
                Catalog = catalog,
                Price = 1500.0,
                Stock = 3,
                Image = imageBase64
            };

            Item item2 = new Item
            {
                Title = "Notebook HP",
                Description = "Description 2",
                Catalog = catalog,
                Price = 1500.0,
                Stock = 7,
                Image = imageBase64
            };

            catalog.AddItem(item1);
            catalog.AddItem(item2);

            cluster.ClusterItems.Add(item1);
            cluster.ClusterItems.Add(item2);
            cluster.CanonicalItem = item1;

            return cluster;
        }

        [TestMethod]
        public void CreateReservation_WithValidClusterAndQuantity_CreatesAndPersistsReservation()
        {
            // Arrange
            Cluster cluster = BuildClusterWithTwoItems();
            int quantityToReserve = 5;

            // Act
            Reservation reservation = _reservationService.CreateReservation(cluster, quantityToReserve);

            // Assert
            Assert.IsNotNull(reservation, "Reservation should not be null.");
            Assert.AreEqual(cluster, reservation.Cluster, "Reservation should reference the passed cluster.");
            Assert.AreEqual(quantityToReserve, reservation.QuantityToReserve, "QuantityToReserve should match requested quantity.");
            Assert.AreEqual(10, reservation.ClusterTotalStock, "ClusterTotalStock should be the sum of item stocks (3 + 7).");

            Assert.AreEqual(1, _fakeReservationRepository.SavedReservations.Count,
                "Repository should have exactly one saved reservation.");

            Assert.AreSame(reservation, _fakeReservationRepository.SavedReservations[0],
                "The saved reservation should be the same instance returned by the service.");
        }

        [TestMethod]
        public void CreateReservation_WithNullCluster_ThrowsArgumentNullException()
        {
            // Arrange
            Cluster nullCluster = null;
            int quantityToReserve = 5;

            // Act + Assert
            Assert.ThrowsException<ArgumentNullException>(
                () => _reservationService.CreateReservation(nullCluster, quantityToReserve),
                "Creating a reservation with a null cluster should throw ArgumentNullException.");
        }

        [TestMethod]
        public void CreateReservation_WithInvalidQuantity_ThrowsArgumentException()
        {
            // Arrange
            Cluster cluster = BuildClusterWithTwoItems();

            // Act + Assert
            Assert.ThrowsException<ArgumentException>(
                () => _reservationService.CreateReservation(cluster, 0),
                "Creating a reservation with quantity 0 should not be allowed.");

            Assert.ThrowsException<ArgumentException>(
                () => _reservationService.CreateReservation(cluster, -3),
                "Creating a reservation with negative quantity should not be allowed.");
        }
    }

    internal class FakeReservationRepository : ReservationRepository
    {
        private readonly List<Reservation> _savedReservations = new List<Reservation>();

        public IList<Reservation> SavedReservations
        {
            get { return _savedReservations.AsReadOnly(); }
        }

        public void Add(Reservation reservation)
        {
            if (reservation == null)
            {
                throw new ArgumentNullException(nameof(reservation));
            }

            _savedReservations.Add(reservation);
        }
    }
}

