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
    
[TestMethod]
    public void CreateItem_WhenTitleLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string maslargo = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.titulo = maslargo);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres.", ex2.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenMarcaIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.marca = "";
        Assert.AreEqual("", item.marca);

        item.marca = null;
        Assert.AreEqual(null, item.marca);
    }

  
    
}