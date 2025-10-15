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
            var catalogo = new Catalog ("Cat1" , "Desc1");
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
            var catalogo1 = new Catalog("Cat1", "Desc1");
            var catalogo2 = new Catalog("Cat2", "Desc2");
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
            var catalogo = new Catalog("Cat1" ,  "Desc1" );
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
        
        [TestMethod]
        public void Equals_ComparaConDistintosObjetos()
        {
            var catalogo = new Catalog("Cat1", "Desc1");
            var item1 = new Item { Id = 1 };
            var item2 = new Item { Id = 2 };

            var resultado1 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2,
                J_Titulo = 1.0,
                J_Desc = 2.0,
                Marca_Eq = 3,
                Modelo_Eq = 4,
                Score = 0.85
            };

            var resultado2 = new DeteccionResultado
            {
                Catalogo = catalogo,
                Item1 = item1,
                Item2 = item2,
                J_Titulo = 1.0,
                J_Desc = 2.0,
                Marca_Eq = 3,
                Modelo_Eq = 4,
                Score = 0.85
            };

            var resultado3 = new DeteccionResultado
            {
                Catalogo = new Catalog("Cat2", "Desc2"),
                Item1 = new Item { Id = 3 },
                Item2 = new Item { Id = 4 },
                J_Titulo = 0.5,
                J_Desc = 0.6,
                Marca_Eq = 7,
                Modelo_Eq = 8,
                Score = 0.15
            };

            Assert.IsTrue(resultado1.Equals(resultado1)); // mismo objeto
            Assert.IsTrue(resultado1.Equals(resultado2)); // mismos datos
            Assert.IsFalse(resultado1.Equals(resultado3)); // diferentes datos
            Assert.IsFalse(resultado1.Equals(null)); // null
            Assert.IsFalse(resultado1.Equals("otro tipo")); // tipo diferente
        }

        
[TestMethod]
        public void PropiedadesNumericas_AsignacionYLectura()
        {
            var resultado = new DeteccionResultado();
            resultado.J_Titulo = 1.0;
            resultado.J_Desc = 2.0;
            resultado.Marca_Eq = 3;
            resultado.Modelo_Eq = 4;
        
            Assert.AreEqual(1.0, resultado.J_Titulo);
            Assert.AreEqual(2.0, resultado.J_Desc);
            Assert.AreEqual(3, resultado.Marca_Eq);
            Assert.AreEqual(4, resultado.Modelo_Eq);
        }
        
        
    }
