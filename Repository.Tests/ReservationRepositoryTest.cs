using System;
using System.Linq;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository;

namespace Repository.Tests
{
    [TestClass]
    public class ReservationRepositoryTests
    {
        private SqlContext CreateInMemoryContext()
        {
            DbContextOptions<SqlContext> options =
                new DbContextOptionsBuilder<SqlContext>()
                    .UseInMemoryDatabase(Guid.NewGuid().ToString())
                    .Options;

            SqlContext context = new SqlContext(options);
            return context;
        }

        private Catalog BuildCatalog()
        {
            Catalog catalog = new Catalog("Test catalog", "Test description");
            return catalog;
        }

        private Cluster BuildClusterWithTwoItems(Catalog catalog)
        {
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
        public void Ctor_WithNullContext_ThrowsArgumentNullException()
        {

            SqlContext nullContext = null;


            Assert.ThrowsException<ArgumentNullException>(() => new ReservationRepository(nullContext));
        }
        
    [TestMethod]
        public void Add_PersistsReservationInDatabase()
        {
          
            SqlContext context = CreateInMemoryContext();
            ReservationRepository repository = new ReservationRepository(context);

            Catalog catalog = BuildCatalog();
            Cluster cluster = BuildClusterWithTwoItems(catalog);

            context.Catalogs.Add(catalog);
            context.SaveChanges();

            Reservation reservation = Reservation.Create(cluster, 5);
            reservation.Id = 100; 

            
            repository.Add(reservation);

          
            int count = context.Reservas.Count();
            Assert.AreEqual(1, count, "There should be exactly one reservation in the database.");
        }

        [TestMethod]
        public void GetById_ExistingReservation_ReturnsReservationWithClusterAndItems()
        {
       
            SqlContext context = CreateInMemoryContext();
            Catalog catalog = BuildCatalog();
            Cluster cluster = BuildClusterWithTwoItems(catalog);

            context.Catalogs.Add(catalog);
            context.SaveChanges();

            Reservation reservation = Reservation.Create(cluster, 5);
            reservation.Id = 200;

            context.Reservas.Add(reservation);
            context.SaveChanges();

            ReservationRepository repository = new ReservationRepository(context);

        
            Reservation loaded = repository.GetById(200);

      
            Assert.IsNotNull(loaded, "Reservation should be found by Id.");
            Assert.IsNotNull(loaded.Cluster, "Cluster should be eagerly loaded.");
            Assert.IsNotNull(loaded.Cluster.ClusterItems, "ClusterItems should be eagerly loaded.");
            int itemCount = loaded.Cluster.ClusterItems.Count;
            Assert.AreEqual(2, itemCount, "Cluster should contain the two items.");
        }

        [TestMethod]
        public void GetById_NonExistingReservation_ReturnsNull()
        {
       
            SqlContext context = CreateInMemoryContext();
            ReservationRepository repository = new ReservationRepository(context);

        
            Reservation loaded = repository.GetById(999);

 
            Assert.IsNull(loaded, "Non existing reservation Id should return null.");
        }
    }
    
}