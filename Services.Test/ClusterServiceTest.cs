
using Services;
using Repository;
using Domain;
using Services.DTOs;
using System.Reflection;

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

        [TestInitialize]
        public void Setup()
        {
            _catalogRepo = new CatalogRepository();
            _service = new ClusterService(_catalogRepo);

            _catalog = new Catalog("Electrónica", "Productos tecnológicos");
            _catalogRepo.Add(_catalog);

            _catalogDto = new CatalogDTO
            {
                Title = _catalog.Title,
                Description = _catalog.Description,
                Clusters = new List<ClusterDTO>()
            };

           
            _audit = new AuditService();
            _session = new SessionManager();
            _session.Login(new UserDTO { Nombre = "Ana", Apellido = "García", Email = "ana@mail.com", Role = true });

            InjectPrivate(_service, "_auditService", _audit);
            InjectPrivate(_service, "_sessionManager", _session);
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
                _canonical = new ItemDTO { id = item.Id, Title = item.Title },
                _catalog = _catalogDto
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
            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = 1 }, _catalog = _catalogDto };
            _catalogDto.Clusters.Add(dtoCluster);

            Assert.ThrowsException<InvalidOperationException>(() => _service.AddCluster(_catalogDto, dtoCluster));
        }


        [TestMethod]
        public void MergeMember_HappyPath_RemovesMember_KeepsCanonical()
        {
            var canonical = new Item { Id = 1, Title = "Laptop", Description = "Descripción larga", Catalog = _catalog };
            var member    = new Item { Id = 2, Title = "Notebook", Description = "Corta", Catalog = _catalog };

            var cluster = new Cluster(_catalog);
            cluster.AddItemToCluster(canonical, cluster);
            cluster.AddItemToCluster(member, cluster);
            _catalog.Clusters.Add(cluster);

            var clusterDto = new ClusterDTO { _canonical = new ItemDTO { id = canonical.Id }, _catalog = _catalogDto };
            var memberDto  = new ItemDTO { id = member.Id };

            _service.MergeMember(clusterDto, memberDto);

            Assert.AreEqual(1, cluster.ClusterItems.Count);
            Assert.AreEqual(canonical.Id, cluster.CanonicalItem.Id);
        }

        [TestMethod]
        public void MergeMember_NullClusterDto_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => _service.MergeMember(null!, new ItemDTO { id = 1 }));
        }

        [TestMethod]
        public void MergeMember_CanonicalIsNull_Throws()
        {
            var clusterDto = new ClusterDTO { _canonical = null, _catalog = _catalogDto };
            Assert.ThrowsException<ArgumentNullException>(() => _service.MergeMember(clusterDto, new ItemDTO { id = 5 }));
        }

        [TestMethod]
        public void MergeMember_ClusterNotFoundByCanonical_Throws()
        {
            var clusDto = new ClusterDTO { _canonical = new ItemDTO { id = 999 }, _catalog = _catalogDto };
            Assert.ThrowsException<ArgumentException>(() => _service.MergeMember(clusDto, new ItemDTO { id = 5 }));
        }

        [TestMethod]
        public void MergeMember_MemberNotInsideCluster_Throws()
        {
            var canonical = new Item { Id = 1, Title = "A", Catalog = _catalog };
            var clus = new Cluster(_catalog);
            clus.AddItemToCluster(canonical, clus);
            _catalog.Clusters.Add(clus);

            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = canonical.Id }, _catalog = _catalogDto };
            var memberDto = new ItemDTO { id = 777 };

            Assert.ThrowsException<ArgumentException>(() => _service.MergeMember(dtoCluster, memberDto));
        }

        [TestMethod]
        public void MergeMember_TryingToMergeCanonicalIntoItself_Throws()
        {
            var canonical = new Item { Id = 1, Title = "A", Catalog = _catalog };
            var other = new Item { Id = 2, Title = "B", Catalog = _catalog };

            var clus = new Cluster(_catalog);
            clus.AddItemToCluster(canonical, clus);
            clus.AddItemToCluster(other, clus);
            _catalog.Clusters.Add(clus);

            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = canonical.Id }, _catalog = _catalogDto };

            Assert.ThrowsException<InvalidOperationException>(() =>
                _service.MergeMember(dtoCluster, new ItemDTO { id = canonical.Id }));
        }

    

        [TestMethod]
        public void RemoveCluster_HappyPath_RemovesExisting()
        {
            var clus = new Cluster(_catalog);
            _catalog.Clusters.Add(clus);

            var dto = new ClusterDTO { _canonical = new ItemDTO { id = -1 }, _catalog = _catalogDto };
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
            var dto = new ClusterDTO { _canonical = new ItemDTO { id = 1 }, _catalog = otherDto };

            Assert.ThrowsException<ArgumentException>(() => _service.RemoveCluster(otherDto, dto));
        }

        [TestMethod]
        public void RemoveCluster_ClusterNotFoundAndNoFirst_Throws()
        {
            var dto = new ClusterDTO { _canonical = new ItemDTO { id = 999 }, _catalog = _catalogDto };
            Assert.ThrowsException<ArgumentException>(() => _service.RemoveCluster(_catalogDto, dto));
        }

        

        [TestMethod]
        public void GetClusters_ReturnsList()
        {
            var dtoCluster = new ClusterDTO { _canonical = new ItemDTO { id = 1, Title = "C" }, _catalog = _catalogDto };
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
        public void MergeClusters_HappyPath_MergesAndRemovesB()
        {
            var a = new Cluster(_catalog);
            var b = new Cluster(_catalog);
            var ia = new Item { Id = 1, Title = "A", Catalog = _catalog };
            var ib = new Item { Id = 2, Title = "B", Catalog = _catalog };
            a.AddItemToCluster(ia, a);
            b.AddItemToCluster(ib, b);
            _catalog.Clusters.Add(a);
            _catalog.Clusters.Add(b);

            var dtoA = new ClusterDTO { _canonical = new ItemDTO { id = ia.Id }, _catalog = _catalogDto };
            var dtoB = new ClusterDTO { _canonical = new ItemDTO { id = ib.Id }, _catalog = _catalogDto };

            var merged = _service.MergeClusters(dtoA, dtoB);

            Assert.IsNotNull(merged);
            Assert.AreEqual(1, _catalog.Clusters.Count);
        }

        [TestMethod]
        public void MergeClusters_NullResolvedCluster_Throws()
        {
            var a = new Cluster(_catalog);
            var ia = new Item { Id = 10, Title = "A", Catalog = _catalog };
            a.AddItemToCluster(ia, a);
            _catalog.Clusters.Add(a);

            var dtoA = new ClusterDTO { _canonical = new ItemDTO { id = ia.Id }, _catalog = _catalogDto };
            var dtoB = new ClusterDTO { _canonical = new ItemDTO { id = 999 }, _catalog = _catalogDto };

            var ex = Assert.ThrowsException<ArgumentNullException>(() => _service.MergeClusters(dtoA, dtoB));
            StringAssert.Contains(ex.Message, "Los clústeres no pueden ser nulos");
        }

        [TestMethod]
        public void MergeClusters_SameCluster_Throws()
        {
            var a = new Cluster(_catalog);
            var i = new Item { Id = 7, Title = "X", Catalog = _catalog };
            a.AddItemToCluster(i, a);
            _catalog.Clusters.Add(a);

            var dtoA = new ClusterDTO { _canonical = new ItemDTO { id = i.Id }, _catalog = _catalogDto };
            var dtoB = new ClusterDTO { _canonical = new ItemDTO { id = i.Id }, _catalog = _catalogDto };

            Assert.ThrowsException<ArgumentException>(() => _service.MergeClusters(dtoA, dtoB));
        }

        [TestMethod]
        public void MergeClusters_DifferentCatalogs_Throws()
        {
            var other = new Catalog("Ropa", "Cat 2");
            _catalogRepo.Add(other);

            var ca = new Cluster(_catalog);
            var cb = new Cluster(other);
            var ia = new Item { Id = 1, Title = "A", Catalog = _catalog };
            var ib = new Item { Id = 2, Title = "B", Catalog = other };
            ca.AddItemToCluster(ia, ca);
            cb.AddItemToCluster(ib, cb);

            _catalog.Clusters.Add(ca);
            other.Clusters.Add(cb);

            var dtoA = new ClusterDTO { _canonical = new ItemDTO { id = ia.Id }, _catalog = _catalogDto };
            var dtoB = new ClusterDTO { _canonical = new ItemDTO { id = ib.Id }, _catalog = new CatalogDTO { Title = other.Title, Description = other.Description } };

            Assert.ThrowsException<InvalidOperationException>(() => _service.MergeClusters(dtoA, dtoB));
        }

        
        [TestMethod]
        public void RemoveItemFromCluster_ItemNotInAnyCluster_ReturnsEarly_NoLog()
        {
            var i = new Item { Id = 100, Title = "Solo", Catalog = _catalog };
            _catalog.Items.Add(i);

            _service.RemoveItemFromCluster(new ItemDTO { id = i.Id, Title = i.Title });

            
            Assert.AreEqual(0, _audit.ObtenerLogs().Count());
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
            Assert.IsTrue(_audit.ObtenerLogs().Any(l => l.Accion.Contains("Ítem eliminado de cluster")));
        }

        [TestMethod]
        public void RemoveItemFromCluster_RemovesMember_ClusterEndsWithOne_RemovesClusterAndLogs()
        {
            var i1 = new Item { Id = 10, Title = "A", Catalog = _catalog };
            var i2 = new Item { Id = 20, Title = "B", Catalog = _catalog };
            _catalog.Items.AddRange(new[] { i1, i2 });

            var clus = new Cluster(_catalog);
            clus.AddItemToCluster(i1, clus);
            clus.AddItemToCluster(i2, clus);
            _catalog.Clusters.Add(clus);

            _service.RemoveItemFromCluster(new ItemDTO { id = i2.Id, Title = i2.Title });

            Assert.AreEqual(0, _catalog.Clusters.Count);
            Assert.IsTrue(_audit.ObtenerLogs().Any(l => l.Accion.Contains("Cluster eliminado")));
        }
    }
}
