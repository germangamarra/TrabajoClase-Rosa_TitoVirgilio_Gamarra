namespace Domain.Tests;
[TestClass]
public class ItemTests
{
    [TestMethod]
    public void CreateItem_WhenValidParameters_ShouldCreateItem()
    {
        Item item = new Item();
        item.id = 1;
        item.titulo = "titulo";
        item.marca = "";
        item.modelo = "";
        item.descripcion = "obligatoria";
        item.categoria = "";
        item.catalogo = "";
        Assert.AreEqual(1,item.id);
        Assert.AreEqual("titulo", item.titulo);
        Assert.AreEqual("", item.marca);
        Assert.AreEqual("", item.modelo);
        Assert.AreEqual("obligatoria", item.descripcion);
        Assert.AreEqual("", item.categoria);
        Assert.AreEqual("", item.catalogo);
    }
}