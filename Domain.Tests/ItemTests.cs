namespace Domain.Tests;

using Domain;

[TestClass]
public class ItemTests
{
    [TestMethod]
    public void CreateItem_WhenValidParameters_ShouldCreateItem()
    {
        //Arrange
        Item item = new Item();
        //Act
        item.id = 1;
        item.titulo = "titulo";
        item.marca = "";
        item.modelo = "";
        item.descripcion = "obligatoria";
        item.categoria = "";
        item.catalogo = "";
        //Assert
        Assert.AreEqual(1,item.id);
        Assert.AreEqual("titulo", item.titulo);
        Assert.AreEqual("", item.marca);
        Assert.AreEqual("", item.modelo);
        Assert.AreEqual("obligatoria", item.descripcion);
        Assert.AreEqual("", item.categoria);
        Assert.AreEqual("", item.catalogo);
    }

    [TestMethod]
    public void CreateItem_WhenEmptyTitle_ShouldThrowArgumentException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var item = new Item();
            item.titulo = "";
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }

}