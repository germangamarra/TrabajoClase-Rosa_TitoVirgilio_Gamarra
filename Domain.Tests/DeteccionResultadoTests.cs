namespace Domain.Tests;
using Domain;
 [TestClass]
    public class DeteccionResultadoTests
    {
        [TestMethod]
        public void Clasificacion_DeberiaSerDuplicadoSugerido()
        {
            var dr = new DeteccionResultado { Score = 0.8 };
            Assert.AreEqual("Duplicado sugerido", dr.Clasificacion);
        }

        [TestMethod]
        public void Clasificacion_DeberiaSerPosibleDuplicado()
        {
            var dr = new DeteccionResultado { Score = 0.65 };
            Assert.AreEqual("Posible duplicado", dr.Clasificacion);
        }

        [TestMethod]
        public void Clasificacion_DeberiaSerSinRelacion()
        {
            var dr = new DeteccionResultado { Score = 0.5 };
            Assert.AreEqual("Sin relación", dr.Clasificacion);
        }

        [TestMethod]
        [ExpectedException(typeof(NotImplementedException))]
        public void Clasificacion_Set_DeberiaLanzarExcepcion()
        {
            var dr = new DeteccionResultado();
            dr.Clasificacion = "algo";
        }

        [TestMethod]
        public void Equals_DebeRetornarTrueSiSonIguales()
        {
            var catalogo = new Catalog { Title = "Cat1" , Description = "Desc1"};
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };

            var dr1 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2
            };

            var dr2 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2
            };

            Assert.IsTrue(dr1.Equals(dr2));
        }

        [TestMethod]
        public void Equals_DebeRetornarFalseSiNoSonIguales()
        {
            var catalogo1 = new Catalog { Title = "Cat1" };
            var catalogo2 = new Catalog { Title = "Cat2" };
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };

            var dr1 = new DeteccionResultado
            {
                Catalogo = catalogo1,
                Item1 = item1,
                Item2 = item2
            };

            var dr2 = new DeteccionResultado
            {
                Catalogo = catalogo2,
                Item1 = item1,
                Item2 = item2
            };

            Assert.IsFalse(dr1.Equals(dr2));
        }

        [TestMethod]
        public void GetHashCode_DebeSerIgualParaObjetosIguales()
        {
            var catalogo = new Catalog { Title = "Cat1" , Description = "Desc1" };
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };

            var dr1 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2
            };

            var dr2 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2
            };

            Assert.AreEqual(dr1.GetHashCode(), dr2.GetHashCode());
        }
    }
