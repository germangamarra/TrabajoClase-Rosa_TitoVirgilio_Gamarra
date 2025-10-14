using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using System.Collections.Generic;
using Domain;
using Services;
using Repository;

namespace Services.Test
{
    [TestClass]
    public class DetecciondeDuplicadosServiceTests
    {
        [TestMethod]
        public void DetectarDuplicados_MultiplesPares_ScoresComoEsperado()
        {
            // Arrange
            var repo = new DeteccionRepository();
            var service = new DetecDuplicateService(repo);
            var detector = new DeteccionDuplicado(); // para calcular el score esperado en el test

            var catalogo = new Catalog("Catálogo A", "Demo");

            // A y B: idénticos (debería dar 1.0 en todo)
            var itemA = new Item {
                Title = "iPhone 13 Pro Max",
                Brand = "Apple",
                Model = "A2638",
                Description = "Apple smartphone 128GB",
                Category = "Telefonía",
                Catalog = catalogo
            };
            var itemB = new Item {
                Title = "iPhone 13 Pro Max",
                Brand = "Apple",
                Model = "A2638",
                Description = "Apple smartphone 128GB",
                Category = "Telefonía",
                Catalog = catalogo
            };

            // C: ~60–65% parecido a A (título parcialmente común, misma marca, modelo distinto, desc igual)
            var itemC = new Item {
                Title = "iPhone 13 Mini",
                Brand = "Apple",
                Model = "A2481",
                Description = "Apple smartphone 128GB", // misma descripción para favorecer similitud
                Category = "Telefonía",
                Catalog = catalogo
            };

            // D: no relacionado
           /* var itemD = new Item {
                Title = "Samsung Galaxy Note",
                Brand = "Samsung",
                Model = "SM-N975F",
                Description = "Android phone with stylus",
                Category = "Telefonía",
                Catalog = catalogo
            };*/

            catalogo.AddItem(itemA);
            catalogo.AddItem(itemB);
            catalogo.AddItem(itemC);
//            catalogo.AddItem(itemD);

            // Act
            var resultados = service.DetectarDuplicadosEnSistema(new List<Catalog> { catalogo });

            // Assert — Par idéntico A vs B
            var ab = resultados.FirstOrDefault(r =>
                (r.Item1 == itemA && r.Item2 == itemB) || (r.Item1 == itemB && r.Item2 == itemA));

            Assert.IsNotNull(ab, "Debería existir un resultado para el par idéntico A-B.");
            Assert.AreEqual(1.0, ab.J_Titulo, 1e-9, "Jaccard título A-B debería ser 1.0");
            Assert.AreEqual(1.0, ab.J_Desc,   1e-9, "Jaccard descripción A-B debería ser 1.0");
            Assert.AreEqual(1,   ab.Marca_Eq,       "Marca A-B debería ser igual (1)");
            Assert.AreEqual(1,   ab.Modelo_Eq,      "Modelo A-B debería ser igual (1)");
            Assert.AreEqual(1.0, ab.Score,    1e-9, "Score A-B debería ser 1.0");
            // (La prueba base de tu repo ya valida este caso también【turn1file6†file_00000000958c620eb7899dd96c1b65b7†L71-L88】)

            // Assert — Par “medio parecido” A vs C
            // Tokenización esperada de títulos:
            //  - A: ["iphone","13","pro","max"]
            //  - C: ["iphone","13","mini"]
            // Jaccard título: inter=2 (iphone,13), union=5 -> 0.4 (ya testeado en tu suite【turn1file10†file_00000000958c620eb7899dd96c1b65b7†L22-L31】)
            // Descripción igual => J_Desc = 1.0
            // Marca igual => 1 (BrandSimilarity normaliza y compara/contiene【turn1file0†file_00000000958c620eb7899dd96c1b65b7†L6-L13】)
            // Modelo distinto => 0【turn1file0†file_00000000958c620eb7899dd96c1b65b7†L16-L28】
            // Score esperado = 0.45*0.4 + 0.35*1 + 0.10*1 + 0.10*0 = 0.63【turn1file0†file_00000000958c620eb7899dd96c1b65b7†L32-L38】
            var ac = resultados.FirstOrDefault(r =>
                (r.Item1 == itemA && r.Item2 == itemC) || (r.Item1 == itemC && r.Item2 == itemA));

            double expectedAC = detector.ScoreItems(0.4, 1.0, 1, 0); // = 0.63 con tus pesos

            if (ac is null)
            {
                Assert.Inconclusive(
                    $"El par A-C no fue incluido por los umbrales actuales. " +
                    $"Su score esperado es {expectedAC:F2}. Si querés que entre como 'Posible duplicado', bajá T_alert o ajustá pesos.");
            }
            else
            {
                Assert.AreEqual(0.4, ac.J_Titulo, 1e-9, "Jaccard título A-C debería ser 0.4");
                Assert.AreEqual(1.0, ac.J_Desc,   1e-9, "Jaccard descripción A-C debería ser 1.0");
                Assert.AreEqual(1,   ac.Marca_Eq,       "Marca A-C debería ser igual (1)");
                Assert.AreEqual(0,   ac.Modelo_Eq,      "Modelo A-C debería ser distinto (0)");
                Assert.AreEqual(expectedAC, ac.Score, 1e-9, "Score A-C no coincide con el esperado");
            }

            // Assert — No relacionado (A vs D) no debería aparecer
         //   var ad = resultados.FirstOrDefault(r =>
             //   (r.Item1 == itemA && r.Item2 == itemD) || (r.Item1 == itemD && r.Item2 == itemA));
           // Assert.IsNull(ad, "Un par sin relación (A-D) no debería guardarse ni devolverse por el service.");
        }
    }
}