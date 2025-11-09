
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
    }
}