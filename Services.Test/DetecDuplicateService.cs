using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Services;
using Repository;
using System.Collections.Generic;

namespace Domain.Tests
{
    [TestClass]
    public class DeteccionDuplicadoTests
    {
        [TestMethod]
        public void DetectarDuplicadosEnSistema_DevuelveResultadosEsperados()
        {
            // Arrange
            var catalogo = new Catalog("Catálogo A", "Descripción de prueba");

            var item1 = new Item
            {
                Title = "Motor",
                Brand = "MarcaX",
                Model = "MX100",
                Description = "Motor eléctrico de 100HP",
                Category = "Equipos",
                Catalog = catalogo
            };

            var item2 = new Item
            {
                Title = "Motor",
                Brand = "MarcaX",
                Model = "MX100",
                Description = "Motor eléctrico de 100HP",
                Category = "Equipos",
                Catalog = catalogo
            };

            catalogo.AddItem(item1);
            catalogo.AddItem(item2);

            var catalogos = new List<Catalog> { catalogo };

            var repo = new DeteccionRepository();
            var detector = new DeteccionDuplicado(); // debe tener lógica simple para comparar
            var service = new DetecDuplicateService(repo);

            // Act
            var resultados = service.DetectarDuplicadosEnSistema(catalogos);

            // Assert
            Assert.AreEqual(1, resultados.Count);
            Assert.AreEqual(item1, resultados[0].Item1);
            Assert.AreEqual(item2, resultados[0].Item2);
            Assert.AreEqual(catalogo, resultados[0].Catalogo);
            Assert.AreEqual(1.0, resultados[0].J_Titulo);
            Assert.AreEqual(1.0, resultados[0].J_Desc);
            Assert.AreEqual(1, resultados[0].Marca_Eq);     
            Assert.AreEqual(1, resultados[0].Modelo_Eq);
            Assert.AreEqual(1.0, resultados[0].Score);
            
        }
    }
}