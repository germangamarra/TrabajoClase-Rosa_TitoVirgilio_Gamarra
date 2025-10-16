
namespace Services.Test
{
    [TestClass]
    public class AuditServiceTests
    {
        private AuditService _audit = null!;

        [TestInitialize]
        public void Setup()
        {
            _audit = new AuditService();
        }

        [TestMethod]
        public void ObtenerLogs_InitiallyEmpty_ShouldReturnEmpty()
        {
            // Act
            var logs = _audit.GetLogs();

            // Assert
            Assert.IsNotNull(logs);
            Assert.AreEqual(0, logs.Count());
        }

        [TestMethod]
        public void Registrar_ShouldAddEntry_WithCorrectFields_AndWriteToConsole()
        {
            // Arrange
            var usuario = "Ana García";
            var accion  = "Cluster eliminado";
            var detalle = "Se eliminó por quedar con 1 ítem";
            var sw = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(sw);

            try
            {
                var before = _audit.GetLogs().Count();

                // Act
                var t0 = DateTime.UtcNow.AddSeconds(-1); // margen
                _audit.Register(usuario, accion, detalle);
                var t1 = DateTime.UtcNow.AddSeconds(1);

                // Assert
                var logs = _audit.GetLogs().ToList();
                Assert.AreEqual(before + 1, logs.Count);

                var last = logs.Last();
                Assert.IsNotNull(last);

                // Campos
                Assert.AreEqual(usuario, last.User);
                Assert.AreEqual(accion, last.Action);
                Assert.AreEqual(detalle, last.Detail);

                // Timestamp razonable
                Assert.IsTrue(last.Timestamp >= t0 && last.Timestamp <= t1, 
                    $"Timestamp fuera de rango: {last.Timestamp:o}");

                // Consola tiene algo (no asumimos formato exacto)
                var output = sw.ToString();
                Assert.IsFalse(string.IsNullOrWhiteSpace(output));
                // Ayuda extra: generalmente ToString contiene los campos
                Assert.IsTrue(output.Contains(accion) || output.Contains(usuario) || output.Contains(detalle));
            }
            finally
            {
                // Restaurar consola
                Console.SetOut(originalOut);
            }
        }

        [TestMethod]
        public void Registrar_MultipleEntries_ShouldPreserveOrderAndCount()
        {
            // Arrange
            _audit.Register("U1", "A1", "D1");
            _audit.Register("U2", "A2", "D2");

            // Act
            var logs = _audit.GetLogs().ToList();

            // Assert
            Assert.AreEqual(2, logs.Count);
            Assert.AreEqual("U1", logs[0].User);
            Assert.AreEqual("A1", logs[0].Action);
            Assert.AreEqual("D1", logs[0].Detail);

            Assert.AreEqual("U2", logs[1].User);
            Assert.AreEqual("A2", logs[1].Action);
            Assert.AreEqual("D2", logs[1].Detail);

        
            Assert.IsTrue(logs[0].Timestamp <= logs[1].Timestamp);
        }

        [TestMethod]
        public void ObtenerLogs_ReturnsLiveView_ShouldReflectNewEntries()
        {
         
            var enumerable = _audit.GetLogs(); 

          
            Assert.AreEqual(0, enumerable.Count());

           
            _audit.Register("U", "A", "D");

          
            Assert.AreEqual(1, enumerable.Count());
            var entry = enumerable.Single();
            Assert.AreEqual("U", entry.User);
            Assert.AreEqual("A", entry.Action);
            Assert.AreEqual("D", entry.Detail);
        }
    }
} 