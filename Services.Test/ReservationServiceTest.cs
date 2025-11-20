using Microsoft.EntityFrameworkCore;
using Repository;
using Domain;

namespace Services.Tests
{
    [TestClass]
    public class ReservationServiceTests
    {
        private SqlContext _context = null!;
        private ReservationRepository _reservationRepo = null!;
        private CatalogRepository _catalogRepo = null!;
        private ReservationService _service = null!;

        private Item CreateValidItem(string title, Catalog catalog)
        {
            return new Item
            {
                Title = title,
                Description = "Desc",
                Brand = "Marca",
                Model = "Modelo",
                Category = "Categoria",
                Price = 100,
                Stock = 10,
                Catalog = catalog
            };
        }
        
        [TestInitialize]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<SqlContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new SqlContext(options);
            _reservationRepo = new ReservationRepository(_context);
            _catalogRepo = new CatalogRepository(_context);
            _service = new ReservationService(_reservationRepo, _catalogRepo);
        }

        [TestMethod]
        public void CreateReservation_ValidCluster_ShouldCreateReservation()
        {
            var catalog = new Catalog("CatTest", "Descripcion de prueba");

            var canonicalItem = new Item
            {
                Title = "CanonTest",
                Description = "Desc",
                Brand = "Marca",
                Model = "Modelo",
                Category = "Cat",
                Catalog = catalog,
                Price = 100,
                Stock = 5
            };

            _context.Catalogs.Add(catalog);
            _context.Items.Add(canonicalItem);
            _context.SaveChanges();

            var cluster = new Cluster(catalog)
            {
                OwnerUserID = "test-user"  
            };            cluster.AddItemToCluster(canonicalItem, cluster);
            cluster.CanonicalItem = canonicalItem;

            catalog.Clusters.Add(cluster);

            _context.Clusters.Add(cluster);
            _context.SaveChanges();
            
            _service.CreateReservation(canonicalItem.Id, 5);

            var reservasEnDb = _context.Reservas.ToList();
            Assert.AreEqual(1, reservasEnDb.Count);

            var stored = reservasEnDb.First();
            Assert.IsNotNull(stored);
            Assert.AreEqual(5, stored.QuantityToReserve);
            Assert.AreEqual(cluster.Id, stored.ClusterId);
        }


        [TestMethod]
        public void CreateReservation_NegativeQuantity_ShouldThrow()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _service.CreateReservation(9999, -5));
        }

        [TestMethod]
        public void CreateReservation_ClusterNotFound_ShouldThrow()
        {
            var ex = Assert.ThrowsException<ArgumentNullException>(() =>
                _service.CreateReservation(9999, 5));

            Assert.AreEqual("cluster", ex.ParamName);
        }

        
        [TestMethod]
        public void CreateReservation_ClusterWithoutCanonical_ShouldUseFirstItemAsCanonical()
        {
            var catalog = new Catalog("C1", "Desc");
            _context.Catalogs.Add(catalog);
            _context.SaveChanges();

            var item = new Item
            {
                Title = "Item1",
                Description = "Desc",
                Brand = "B",
                Model = "M",
                Category = "Cat",
                Stock = 5,
                Price = 10,
                Catalog = catalog
            };

            _context.Items.Add(item);
            _context.SaveChanges();

            var cluster = new Cluster(catalog)
            {
                OwnerUserID = "test-user"
            };

            cluster.AddItemToCluster(item, cluster);
            catalog.Clusters.Add(cluster);
            _context.Clusters.Add(cluster);
            _context.SaveChanges();

            _service.CreateReservation(item.Id, 3);

            var r = _context.Reservas.First();

            Assert.AreEqual("Item1", r.CanonicalTitle);
            Assert.AreEqual(3, r.QuantityToReserve);
        }


        
        [TestMethod]
        public void CreateReservation_MultipleReservations_ShouldStoreAll()
        {
            var catalog = new Catalog("C1", "Desc");
            var item = CreateValidItem("CanonTest", catalog);

            _context.Catalogs.Add(catalog);
            _context.Items.Add(item);
            _context.SaveChanges();

            var cluster = new Cluster(catalog)
            {
                OwnerUserID = "test-user"
            };

            cluster.AddItemToCluster(item, cluster);
            cluster.CanonicalItem = item;

            catalog.Clusters.Add(cluster);
            _context.Clusters.Add(cluster);
            _context.SaveChanges();

            _service.CreateReservation(item.Id, 3);
            _service.CreateReservation(item.Id, 7);

            var all = _context.Reservas.ToList();

            Assert.AreEqual(2, all.Count);
            Assert.AreEqual(3, all[0].QuantityToReserve);
            Assert.AreEqual(7, all[1].QuantityToReserve);
        }

        [TestMethod]
        public void ReservaCreate_ShouldCreateValidReserva()
        {
            var catalog = new Catalog("C1", "Desc");
            
            var item = new Item
            {
                Title = "Canon",
                Description = "Desc",
                Brand = "Marca",
                Model = "Modelo",
                Category = "Categoria",
                Stock = 5,
                Price = 10,
                Catalog = catalog  
            };

         
            _context.Catalogs.Add(catalog);
            _context.Items.Add(item);
            _context.SaveChanges();

          
            var cluster = new Cluster(catalog)
            {
                OwnerUserID = "test-user"   
            };
            cluster.AddItemToCluster(item, cluster);   
            cluster.CanonicalItem = item;

            catalog.Clusters.Add(cluster);

        
            _context.Clusters.Add(cluster);
            _context.SaveChanges();

         
            var reserva = Reservation.Create(cluster, 5);

            Assert.IsNotNull(reserva);
            Assert.AreEqual(cluster.Id, reserva.ClusterId);
            Assert.AreEqual(5, reserva.QuantityToReserve);
        }

    }
}
