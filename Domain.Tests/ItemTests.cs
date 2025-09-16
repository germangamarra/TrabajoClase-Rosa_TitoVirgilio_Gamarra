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
        
        item.titulo = "titulo";
        item.marca = "";
        item.modelo = "";
        item.descripcion = "obligatoria";
        item.categoria = "";
        item.catalogo = "";
        //Assert
        Assert.IsTrue(item.id > 0);  

        Assert.AreEqual("titulo", item.titulo);
        Assert.AreEqual("", item.marca);
        Assert.AreEqual("", item.modelo);
        Assert.AreEqual("obligatoria", item.descripcion);
        Assert.AreEqual("", item.categoria);
        Assert.AreEqual("", item.catalogo);
    }

    [TestMethod]
    public void CreateItem_WhenMultipleItems_ShouldIncrementId()
    {
        var item1 = new Item();
        var item2 = new Item();
        var item3 = new Item();

        Assert.AreEqual(item1.id + 1, item2.id);
        Assert.AreEqual(item2.id + 1, item3.id);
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

    [TestMethod]
    public void CreateItem_WhenMarcaLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();
        string largo = new string('a', 61);
        var ex = Assert.ThrowsException<ArgumentException>(() => item.marca = largo);
        Assert.AreEqual("La marca debe tener entre 1 y 60 caracteres.", ex.Message);
    }
    
    [TestMethod]
    public void createItem_WhenModeloIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.modelo = "";
        Assert.AreEqual("", item.modelo);

        item.modelo = null;
        Assert.AreEqual(null, item.modelo);
    }

    [TestMethod]
    public void CreateItem_WhenModeloLengthIsOutOfRange_ShouldThrowArgumentException()
{
    var item = new Item();
    string largo = new string('a', 61);
    var ex = Assert.ThrowsException<ArgumentException>(() => item.modelo = largo);
    Assert.AreEqual("El modelo debe tener entre 1 y 60 caracteres.", ex.Message);
}
    
    [TestMethod]
    public void CreateItem_WhenEmptyDescription_ShouldThrowArgumentException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var item = new Item();
            item.descripcion = "";
        });
        Assert.AreEqual("La Descripción no puede estar vacía.", ex.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenDescriptionLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string maslargo = new string('a', 401);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.descripcion = maslargo);
        Assert.AreEqual("La Descripción debe tener entre 1 y 400 caracteres.", ex2.Message);
    }
    
    [TestMethod]
    public void createItem_WhenCategoryIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.categoria = "";
        Assert.AreEqual("", item.categoria);

        item.categoria = null;
        Assert.AreEqual(null, item.categoria);
    }
    
    [TestMethod]
    public void CreateItem_WhenCategoryLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string maslargo = new string('a', 41);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.categoria = maslargo);
        Assert.AreEqual("La Categoria debe tener entre 1 y 40 caracteres.", ex2.Message);
    }
    
    [TestMethod]
    public void createItem_WhenCatalogIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.catalogo = "";
        Assert.AreEqual("", item.catalogo);

        item.catalogo = null;
        Assert.AreEqual(null, item.catalogo);
    }
        
    [TestMethod]
    public void CreateItem_WhenCatalogLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string maslargo = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.catalogo = maslargo);
        Assert.AreEqual("El catalogo debe de tener entre 1 y 120 caracteres", ex2.Message);
    }
}