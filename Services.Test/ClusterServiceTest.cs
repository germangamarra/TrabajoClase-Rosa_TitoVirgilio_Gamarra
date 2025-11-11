using Services;
using Repository;
using Domain;
using Services.DTOs;
using System.Reflection;
using Repository.Tests.ContextFactory;

namespace Services.Test
{
    [TestClass]
    public class ClusterService_AllTests
    {
        private ClusterService _service = null!;
        private CatalogRepository _catalogRepo = null!;
        private Catalog _catalog = null!;
        private CatalogDTO _catalogDto = null!;
        private AuditService _audit = null!;
        private SessionManager _session = null!;
        private SqlContext sqlContext;

        [TestInitialize]
        public void Setup()
        {
            sqlContext = SqlContextFactory.CreateInMemoryContext();
            _catalogRepo = new CatalogRepository(sqlContext);
            _service = new ClusterService(_catalogRepo);

            _catalog = new Catalog("Electrónica", "Productos tecnológicos");
            _catalogRepo.Add(_catalog);

            _catalogDto = new CatalogDTO
            {
                Title = _catalog.Title,
                Description = _catalog.Description,
                Clusters = new List<ClusterDTO>()
            };

            //_audit = new AuditService();}
            //_session = new SessionManager();
            //_session.Login(new UserDTO { Name = "Ana", Surname = "García", Email = "ana@mail.com", Role = true });

            InjectPrivate(_service, "_auditService", _audit);
            InjectPrivate(_service, "_sessionManager", _session);
            sqlContext.SaveChanges();
        }

        private static void InjectPrivate(object target, string fieldName, object value)
        {
            var f = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(f, $"No se encontró el campo '{fieldName}' por reflexión.");
            f!.SetValue(target, value);
        }

        [TestMethod]
        public void CreateCluster_HappyPath_AddsToCatalog()
        {
            var created = _service.CreateCluster(new CatalogDTO
            {
                Title = _catalog.Title,
                Description = _catalog.Description
            });

            Assert.IsNotNull(created);
            Assert.AreSame(_catalog, created.Catalog);
            Assert.IsTrue(_catalog.Clusters.Contains(created));
        }

        [TestMethod]
        public void CreateCluster_Null_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.CreateCluster(null!));
        }

        [TestMethod]
        public void AddCluster_HappyPath_AddsExistingClusterFromRepo()
        {
            var item = new Item { Id = 10, Title = "X", Catalog = _catalog };
            var domainCluster = new Cluster(_catalog);
            domainCluster.AddItemToCluster(item, domainCluster);
            _catalog.Clusters.Add(domainCluster);
            var before = _catalog.Clusters.Count;

            var dtoCluster = new ClusterDTO
            {
                _canonical = new ItemDTO { id = item.Id, Title = item.Title }
            };

            _service.AddCluster(_catalogDto, dtoCluster);

            Assert.AreEqual(before + 1, _catalog.Clusters.Count);
            Assert.IsTrue(_catalog.Clusters.Contains(domainCluster));
        }

        [TestMethod]
        public void AddCluster_NullArgs_Throw()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.AddCluster(null!, new ClusterDTO()));
            Assert.ThrowsException<ArgumentNullException>(() => _service.AddCluster(_catalogDto, null!));
        }

        [TestMethod]
        public void AddCluster_DTOAlreadyContainsCluster_Throws()
        {
            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = 1 } };
            _catalogDto.Clusters.Add(dtoCluster);
            Assert.ThrowsException<InvalidOperationException>(() => _service.AddCluster(_catalogDto, dtoCluster));
        }

        [TestMethod]
        public void MergeMember_NullClusterDto_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.MergeMember(null!));
        }

        [TestMethod]
        public void MergeMember_CanonicalIsNull_Throws()
        {
            var clusterDto = new ClusterDTO { _canonical = null };
            Assert.ThrowsException<ArgumentNullException>(() => _service.MergeMember(clusterDto));
        }

        [TestMethod]
        public void MergeMember_ClusterNotFoundByCanonical_Throws()
        {
            var clusDto = new ClusterDTO { _canonical = new ItemDTO { id = 999 } };
            Assert.ThrowsException<ArgumentException>(() => _service.MergeMember(clusDto));
        }

        [TestMethod]
        public void MergeMember_ShouldUpdateCanonicalAndMergeFields()
        {
            var canonical = new Item { Id = 1, Title = "", Description = "desc corta", Brand = "", Model = "", Category = "", Catalog = _catalog };
            var member1 = new Item { Id = 2, Title = "Laptop Lenovo", Description = "Descripción más larga", Brand = "Lenovo", Model = "ThinkPad", Category = "Computadoras", Catalog = _catalog };

            var cluster = new Cluster(_catalog);
            cluster.AddItemToCluster(canonical, cluster);
            cluster.AddItemToCluster(member1, cluster);
            _catalog.Clusters.Add(cluster);

            var clusterDto = new ClusterDTO { _canonical = new ItemDTO { id = canonical.Id } };

            _service.MergeMember(clusterDto);

            Assert.AreEqual(member1.Description, cluster.CanonicalItem.Description);
            Assert.AreEqual("Lenovo", cluster.CanonicalItem.Brand);
            Assert.AreEqual("ThinkPad", cluster.CanonicalItem.Model);
        }

        [TestMethod]
        public void RemoveCluster_HappyPath_RemovesExisting()
        {
            var clus = new Cluster(_catalog);
            _catalog.Clusters.Add(clus);

            var dto = new ClusterDTO { _canonical = new ItemDTO { id = -1 } };
            _service.RemoveCluster(_catalogDto, dto);

            Assert.AreEqual(0, _catalog.Clusters.Count);
        }

        [TestMethod]
        public void RemoveCluster_NullArgs_Throw()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.RemoveCluster(null!, new ClusterDTO()));
            Assert.ThrowsException<ArgumentNullException>(() => _service.RemoveCluster(_catalogDto, null!));
        }

        [TestMethod]
        public void RemoveCluster_CatalogNotFound_Throws()
        {
            var otherDto = new CatalogDTO { Title = "Inexistente", Description = "N/A" };
            var dto = new ClusterDTO { _canonical = new ItemDTO { id = 1 } };
            Assert.ThrowsException<ArgumentException>(() => _service.RemoveCluster(otherDto, dto));
        }

        [TestMethod]
        public void GetClusters_ReturnsList()
        {
            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = 1, Title = "C" } };
            _catalogDto.Clusters.Add(dtoCluster);

            var res = _service.GetClusters(_catalogDto);
            Assert.AreEqual(1, res.Count);
            Assert.AreEqual("C", res[0]._canonical.Title);
        }

        [TestMethod]
        public void GetClusters_Null_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.GetClusters(null!));
        }

        [TestMethod]
        public void RemoveItemFromCluster_ItemNotInAnyCluster_ReturnsEarly_NoLog()
        {
            var i = new Item { Id = 100, Title = "Solo", Catalog = _catalog };
            _catalog.Items.Add(i);
            _service.RemoveItemFromCluster(new ItemDTO { id = i.Id, Title = i.Title });
            Assert.AreEqual(0, _audit.GetLogs().Count());
        }

        [TestMethod]
        public void RemoveItemFromCluster_RemovesMember_LeavesMoreThanOne_LogsRemoval()
        {
            var i1 = new Item { Id = 1, Title = "A", Catalog = _catalog };
            var i2 = new Item { Id = 2, Title = "B", Catalog = _catalog };
            var i3 = new Item { Id = 3, Title = "C", Catalog = _catalog };
            _catalog.Items.AddRange(new[] { i1, i2, i3 });

            var clus = new Cluster(_catalog);
            clus.AddItemToCluster(i1, clus);
            clus.AddItemToCluster(i2, clus);
            clus.AddItemToCluster(i3, clus);
            _catalog.Clusters.Add(clus);

            _service.RemoveItemFromCluster(new ItemDTO { id = i3.Id, Title = i3.Title });

            Assert.AreEqual(2, clus.ClusterItems.Count);
            Assert.IsTrue(_audit.GetLogs().Any(l => l.Action.Contains("Ítem eliminado de cluster")));
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ShouldAddItemsCorrectly()
        {
            var itemA = new Item { Id = 50, Title = "Auriculares", Brand = "Sony", Model = "WH1000", Description = "Inalámbricos", Category = "Audio", Catalog = _catalog };
            var itemB = new Item { Id = 51, Title = "Auriculares Sony", Brand = "Sony", Model = "WH1000", Description = "Inalámbricos", Category = "Audio", Catalog = _catalog };
            _catalog.AddItem(itemA);
            _catalog.AddItem(itemB);

            var itemADTO = new ItemDTO { id = 50 };
            var itemBDTO = new ItemDTO { id = 51 };
            var catalogDTO = new CatalogDTO { Title = _catalog.Title };

            _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO, 10, 199.99, "imagen.png");

            var cluster = _catalog.Clusters.FirstOrDefault();
            Assert.IsNotNull(cluster);
            Assert.IsTrue(cluster.ClusterItems.Contains(itemA));
            Assert.IsTrue(cluster.ClusterItems.Contains(itemB));
            Assert.AreEqual(10, cluster.UmbralCluster);
            Assert.AreEqual(199.99, cluster.CanonicalItem.Price);
        }

        [TestMethod]
        public void AddItemToDuplicateCluster_ItemDoesNotExist_ShouldThrowException()
        {
            var itemADTO = new ItemDTO { id = 999 };
            var itemBDTO = new ItemDTO { id = 51 };
            var catalogDTO = new CatalogDTO { Title = _catalog.Title };

            Assert.ThrowsException<ArgumentException>(() =>
                _service.AddItemToDuplicateCluster(itemADTO, itemBDTO, catalogDTO, 5, 50.0, "img.png"));
        }
    }
}
