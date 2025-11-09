
namespace Domain.Tests
{
    [TestClass]
    public class DeteccionDuplicadoTests
    {
        private DeteccionDuplicado _dup;

        [TestInitialize]
        public void SetUp()
        {
            _dup = new DeteccionDuplicado();
        }
        [TestMethod]
        public void NormaliceText_Lowers_RemovesAccents_Punctuation_And_CollapsesSpaces()
        {
            var raw = "  Nótebook  HP – ¡Nueva! 15.6”   ";
            var norm = _dup.NormaliceText(raw);
            Assert.AreEqual("notebook hp nueva 15 6", norm);
        }
        
        [TestMethod]
        public void TokenizeText_Removes_Stopwords_And_Punctuation()
        {
            var text = "La notebook de HP en caja";
            var toks = _dup.TokenizeText(_dup.NormaliceText(text));
            
            CollectionAssert.DoesNotContain(toks, "la");
            CollectionAssert.DoesNotContain(toks, "de");
            CollectionAssert.DoesNotContain(toks, "en");
        }
        
        [TestMethod]
        public void TokenizeText_Splits_Numbers_15_6()
        {
            var text = "HP Envy 15.6 en caja";
            var toks = _dup.TokenizeText(_dup.NormaliceText(text));
            CollectionAssert.Contains(toks, "15");
            CollectionAssert.Contains(toks, "6");
        }
        
        [TestMethod]
        public void TokenizeText_Stemming_Makes_Nuevo_And_Nueva_Equivalent()
        {
            var a = _dup.TokenizeText(_dup.NormaliceText("Notebook HP nueva"));
            var b = _dup.TokenizeText(_dup.NormaliceText("Notebook HP nuevo"));
            
            CollectionAssert.AreEquivalent(a, b);
        }
        
        [TestMethod]
        public void JaccardSimilarity_Basic_Computation_IsCorrect()
        {
            var A = new List<string> { "a", "b" };
            var B = new List<string> { "a", "b", "c" };

            var j = _dup.JaccardSimilarity(A, B);
            Assert.AreEqual(2.0 / 3.0, j, 1e-9);
        }
        
        [TestMethod]
        public void BrandSimilarity_Matches_Ignoring_Case_And_Accents()
        {
            var eq = _dup.BrandSimilarity("Héwlett-Packard", "hewlett packard");
            Assert.AreEqual(1, eq);
        }

        [TestMethod]
        public void ModelSimilarity_Exact_Normalized_Equality()
        {
            var eq = _dup.ModelSimilarity("GTX 1650", "gtx 1650");
            Assert.AreEqual(1, eq);
        }

        [TestMethod]
        public void ScoreItems_Weights_Are_Applied()
        {
            var score = _dup.ScoreItems(1.0, 0.5, 1, 0);
            Assert.AreEqual(0.725, score, 1e-9);
        }
        [TestMethod]
        public void Umbrales_Returns_Correct_Label()
        {
            Assert.AreEqual("Posible duplicado", _dup.Umbrales(0.60));   
            Assert.AreEqual("Duplicado sugerido", _dup.Umbrales(0.75));  
            Assert.IsNull(_dup.Umbrales(0.59));                          
        }
        
        [TestMethod]
        public void DeteccionDuplicados_E2E_Duplicado_Sugerido()
        {
            
                Item i1 = new Item();
                i1.Title = "Notebook HP Envy 15.6 Nueva en caja";
                i1.Description = "Core i5, 8GB RAM, SSD 256GB";
                i1.Brand = "HP";
                i1.Model = "Envy 15";
                
                Item i2 = new Item();
                i2.Title = "HP Envy 15 6 notebook NUEVO caja"; 
                i2.Description = "Intel core i5, ssd 256 gb, 8 gb ram";
                i2.Brand = "Hewlett Packard";
                i2.Model = "ENVY 15";

            var res = _dup.DeteccionDuplicados(i1, i2);

            Assert.AreEqual("Duplicado sugerido", res.Item3, "Debería superar el umbral alto.");
            Assert.IsTrue(res.Item8 >= 0.75, $"Score esperado >= 0.75, real: {res.Item8}");
        }
        
        [TestMethod]
        public void DeteccionDuplicados_E2E_No_Duplicado()
        {
            Item i1 = new Item();
            i1.Title = "Notebook HP Envy 15.6 Nueva en caja";
            i1.Description = "Core i5, 8GB RAM, SSD 256GB";
            i1.Brand = "HP";
            i1.Model = "Envy 15";
            
            Item i2 = new Item();
            i2.Title = "Licuadora Philips 600W";
            i2.Description = "Vaso de vidrio, 1.5L";
            i2.Brand = "Philips";
            i2.Model = "HR2100";

            var res = _dup.DeteccionDuplicados(i1, i2);

            Assert.IsNull(res.Item3, "No debería clasificarse como duplicado");
            Assert.IsTrue(res.Item8 < 0.60, $"Score esperado < 0.60, real: {res.Item8}");
        }
        
        [TestMethod]
        public void Stemmer_Should_Match_Common_Word_Variants()
        {
            var ejemplos = new List<(string a, string b)>
            {
                ("casas", "casa"),
                ("niños", "niña"),
                ("computadores", "computadora"),
                ("hablando", "hablar"),
                ("corriendo", "correr"),
                ("caminando", "caminar"),
                ("baratos", "barata"),
                ("productos", "producto"),
                ("vendedor", "vendedora"),
                ("comprado", "comprar"),
                ("enviados", "enviar")
            };

            foreach (var (a, b) in ejemplos)
            {
                var tA = _dup.TokenizeText(_dup.NormaliceText(a));
                var tB = _dup.TokenizeText(_dup.NormaliceText(b));

                double sim = _dup.JaccardSimilarity(tA, tB);

                Assert.IsTrue(sim >= 0.9,
                    $"Esperado similitud alta para '{a}' y '{b}', pero fue {sim:F2} ({string.Join(',', tA)} vs {string.Join(',', tB)})");
            }
        }


    }
    
        
}