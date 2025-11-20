using Microsoft.EntityFrameworkCore;
using Repository;
using Repository.Tests.ContextFactory;
using Services;


namespace Services.Test
{
    [TestClass]
    public class AuditServiceTests
    {
        private AuditService _audit = null!;
        private SqlContext sqlContext;

        [TestInitialize]
        public void Setup()
        {
            sqlContext = SqlContextFactory.CreateInMemoryContext();

            var repo = new AuditoryRepository(sqlContext);
            _audit = new AuditService(repo);
        }

        [TestMethod]
        public void ObtenerLogs_InitiallyEmpty_ShouldReturnEmpty()
        {
            var logs = _audit.GetLogs();

            Assert.IsNotNull(logs);
            Assert.AreEqual(0, logs.Count());
        }

        [TestMethod]
        public void Registrar_ShouldAddEntry_WithCorrectFields_AndWriteToConsole()
        {
            var usuario = "Ana García";
            var accion = "Cluster eliminado";
            var detalle = "Se eliminó por quedar con 1 ítem";

            var sw = new StringWriter();
            var originalOut = Console.Out;
            Console.SetOut(sw);

            try
            {
                var before = _audit.GetLogs().Count();

                var t0 = DateTime.UtcNow.AddSeconds(-1);
                _audit.Register(usuario, accion, detalle);
                var t1 = DateTime.UtcNow.AddSeconds(1);

                var logs = _audit.GetLogs().ToList();
                Assert.AreEqual(before + 1, logs.Count);

                var last = logs.Last();

                Assert.AreEqual(usuario, last.User);
                Assert.AreEqual(accion, last.Action);
                Assert.AreEqual(detalle, last.Detail);
                Assert.IsTrue(last.Timestamp >= t0 && last.Timestamp <= t1);

                var output = sw.ToString();
                Assert.IsFalse(string.IsNullOrWhiteSpace(output));
                Assert.IsTrue(output.Contains(accion) || output.Contains(usuario) || output.Contains(detalle));
            }
            finally
            {
                Console.SetOut(originalOut);
            }
        }

        [TestMethod]
        public void Registrar_MultipleEntries_ShouldPreserveOrderAndCount()
        {
            _audit.Register("U1", "A1", "D1");
            _audit.Register("U2", "A2", "D2");

            var logs = _audit.GetLogs().ToList();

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
        public void ObtenerLogs_ReturnsLiveDataAfterNewEntry()
        {
            Assert.AreEqual(0, _audit.GetLogs().Count());

            _audit.Register("U", "A", "D");

            var logs = _audit.GetLogs();

            Assert.AreEqual(1, logs.Count());

            var entry = logs.Single();
            Assert.AreEqual("U", entry.User);
            Assert.AreEqual("A", entry.Action);
            Assert.AreEqual("D", entry.Detail);
        }
        [TestMethod]
        public void ObtenerLogs_ReturnsLogsAfterRegister()
        {
            Assert.AreEqual(0, _audit.GetLogs().Count());

            _audit.Register("U", "A", "D");

            var logs = _audit.GetLogs();
            Assert.AreEqual(1, logs.Count());

            var entry = logs.Single();
            Assert.AreEqual("U", entry.User);
            Assert.AreEqual("A", entry.Action);
            Assert.AreEqual("D", entry.Detail);
        }

        [TestMethod]
        public void ExportCsv_Empty_ReturnsOnlyHeaders()
        {
            DateTime from = DateTime.UtcNow.AddDays(-1);
            DateTime to = DateTime.UtcNow.AddDays(1);

            string csv = _audit.ExportCsv(from, to);

            var lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            Assert.AreEqual(1, lines.Length);
            Assert.AreEqual("Timestamp;User;Action;Detail", lines[0].Trim());
        }

        [TestMethod]
        public void ExportXlsx_ReturnsNonEmptyByteArray()
        {
            var now = DateTime.UtcNow;
            _audit.Register("U", "A", "D");

            byte[] file = _audit.ExportXlsx(now.AddMinutes(-1), now.AddMinutes(1));

            Assert.IsNotNull(file);
            Assert.IsTrue(file.Length > 0);
        }

    }
}
