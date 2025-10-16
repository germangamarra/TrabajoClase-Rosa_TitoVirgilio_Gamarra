using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;
using Repository;
using Domain;
using Services.DTOs;
using System.Collections.Generic;

namespace Services.Test
{
    [TestClass]
    public class ClusterServiceTest
    {
        private ClusterService _service = null!;
        private CatalogRepository _catalogRepo = null!;
        private ItemRepository _itemRepo = null!;
        private Catalog _catalogEntity = null!;
        private CatalogDTO _catalogDto = null!;


        [TestInitialize]
        public void Setup()
        {
            _catalogRepo = new CatalogRepository();
            _service = new ClusterService(_catalogRepo);

            _catalogEntity = new Catalog("Electrónica", "Productos tecnológicos");
            _catalogRepo.Add(_catalogEntity);

            _catalogDto = new CatalogDTO
            {
                Title = _catalogEntity.Title,
                Description = _catalogEntity.Description,
                Clusters = new List<ClusterDTO>()
            };
        }

        [TestMethod]
        public void MergeMember_ShouldKeepSingleCanonicalByRule_AndRemoveMember()
        {
            // Arrange: forzamos que 'canonical' sea el canónico por tener descripción más larga
            var canonical = new Item
            {
                Id = 1,
                Title = "Laptop",
                Brand = "TechBrand",
                Model = "TB1000",
                Description = "Descripción más larga que la del otro ítem",
                Category = "Computadoras",
                Catalog = _catalogEntity
            };

            var member = new Item
            {
                Id = 2,
                Title = "Notebook",
                Brand = "TechBrand",
                Model = "NB2000",
                Description = "Corta",
                Category = "Computadoras",
                Catalog = _catalogEntity
            };

            var cluster = new Cluster(_catalogEntity);
            cluster.AddItemToCluster(canonical, cluster);
            cluster.AddItemToCluster(member, cluster);
            _catalogEntity.Clusters.Add(cluster);

            var clusterDto = new ClusterDTO
            {
                _canonical = new ItemDTO { id = canonical.Id, Title = canonical.Title },
                _catalog = _catalogDto
            };
            var memberDto = new ItemDTO { id = member.Id, Title = member.Title };

            // Act
            _service.MergeMember(clusterDto, memberDto);

            // Assert: quedó un solo item en el cluster
            Assert.AreEqual(1, cluster.ClusterItems.Count);

            // El canónico se mantiene por la regla (descr. más larga)
            Assert.IsNotNull(cluster.CanonicalItem);
            Assert.AreEqual(canonical.Id, cluster.CanonicalItem.Id);

            // Y NO hay concatenación de títulos
            Assert.AreEqual("Laptop", cluster.CanonicalItem.Title);
        }


        [TestMethod]
        public void MergeClusters_ShouldReturnMergedClusterDto()
        {
            // Arrange
            var clusterA = new Cluster(_catalogEntity);
            var clusterB = new Cluster(_catalogEntity);

            var itemA = new Item { Id = 1, Title = "A", Catalog = _catalogEntity };
            var itemB = new Item { Id = 2, Title = "B", Catalog = _catalogEntity };

            clusterA.AddItemToCluster(itemA, clusterA);
            clusterB.AddItemToCluster(itemB, clusterB);

            _catalogEntity.Clusters.Add(clusterA);
            _catalogEntity.Clusters.Add(clusterB);

            var dtoA = new ClusterDTO
            {
                _canonical = new ItemDTO { id = itemA.Id, Title = itemA.Title },
                _catalog = _catalogDto
            };

            var dtoB = new ClusterDTO
            {
                _canonical = new ItemDTO { id = itemB.Id, Title = itemB.Title },
                _catalog = _catalogDto
            };

            // Act
            var merged = _service.MergeClusters(dtoA, dtoB);

            // Assert
            Assert.IsNotNull(merged);
            Assert.AreEqual(_catalogEntity.Title, merged._catalog.Title);
            Assert.IsTrue(merged._canonical.Title.Contains("A") || merged._canonical.Title.Contains("B"));
            Assert.AreEqual(1, _catalogEntity.Clusters.Count);
        }

        [TestMethod]
        public void RemoveCluster_ShouldRemoveFromCatalog()
        {
            // Arrange
            var cluster = new Cluster(_catalogEntity);
            _catalogEntity.Clusters.Add(cluster);

            var clusterDto = new ClusterDTO
            {
                _canonical = new ItemDTO { id = 1, Title = "Test" },
                _catalog = _catalogDto
            };

            // Act
            _service.RemoveCluster(_catalogDto, clusterDto);

            // Assert
            Assert.AreEqual(0, _catalogEntity.Clusters.Count);
        }

        [TestMethod]
        public void GetClusters_ShouldReturnClustersFromCatalogDto()
        {
            // Arrange
            var clusterDto = new ClusterDTO
            {
                _canonical = new ItemDTO { id = 1, Title = "Cluster A" },
                _catalog = _catalogDto
            };
            _catalogDto.Clusters.Add(clusterDto);

            // Act
            var result = _service.GetClusters(_catalogDto);

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual("Cluster A", result[0]._canonical.Title);
        }


        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void MergeMember_MemberIsCanonical_Throws()
        {
            var item = new Item { Id = 1, Catalog = _catalogEntity };
            var cluster = new Cluster(_catalogEntity);
            cluster.AddItemToCluster(item, cluster);
            _catalogEntity.Clusters.Add(cluster);

            var dto = new ClusterDTO { _canonical = new ItemDTO { id = 1 } };
            _service.MergeMember(dto, new ItemDTO { id = 1 });
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void RemoveCluster_CatalogNotFound_Throws()
        {
            var fakeCatalog = new CatalogDTO { Title = "NoExiste" };
            _service.RemoveCluster(fakeCatalog, new ClusterDTO { _canonical = new ItemDTO { id = 1 } });
        }

    }
}
