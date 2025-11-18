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

            var cluster = new Cluster(catalog);
            cluster.AddItemToCluster(canonicalItem, cluster);
            cluster.CanonicalItem = canonicalItem;

            catalog.Clusters.Add(cluster);

       
            _context.Clusters.Add(cluster);
            _context.SaveChanges();

      
            var reserva = _service.CreateReservation("CanonTest", 5);

 
            Assert.IsNotNull(reserva);
            Assert.AreEqual(5, reserva.QuantityToReserve);

            var reservasEnDb = _context.Reservas.ToList();
            Assert.AreEqual(1, reservasEnDb.Count);

            var stored = reservasEnDb.First();
            Assert.AreEqual(cluster.Id, stored.ClusterId);
        }

        [TestMethod]
        public void CreateReservation_NegativeQuantity_ShouldThrow()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _service.CreateReservation("X", -5));
        }

        [TestMethod]
        public void CreateReservation_ClusterNotFound_ShouldThrow()
        {
            var ex = Assert.ThrowsException<ArgumentNullException>(() =>
                _service.CreateReservation("NoExiste", 5));

            Assert.AreEqual("cluster", ex.ParamName);
        }

        
        [TestMethod]
        public void CreateReservation_ClusterWithoutCanonical_ShouldThrow()
        {
            var catalog = new Catalog("C1", "Desc");
            _context.Catalogs.Add(catalog);
            _context.SaveChanges();

            var cluster = new Cluster(catalog); // canonicalItem = null

            catalog.Clusters.Add(cluster);
            _context.Clusters.Add(cluster);
            _context.SaveChanges();

            Assert.ThrowsException<ArgumentNullException>(() =>
                _service.CreateReservation("Algo", 5));
        }

    }
}
