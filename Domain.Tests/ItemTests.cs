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
        
        item.Title = "titulo";
        item.Brand = "";
        item.Model = "";
        item.Description = "obligatoria";
        item.Category = "";
        item.Catalog = "";
        //Assert
        Assert.IsTrue(item.Id > 0);  

        Assert.AreEqual("titulo", item.Title);
        Assert.AreEqual("", item.Brand);
        Assert.AreEqual("", item.Model);
        Assert.AreEqual("obligatoria", item.Description);
        Assert.AreEqual("", item.Category);
        Assert.AreEqual("", item.Catalog);
    }

    [TestMethod]
    public void CreateItem_WhenMultipleItems_ShouldIncrementId()
    {
        var item1 = new Item();
        var item2 = new Item();
        var item3 = new Item();

        Assert.AreEqual(item1.Id + 1, item2.Id);
        Assert.AreEqual(item2.Id + 1, item3.Id);
    }

    
    [TestMethod]
    public void CreateItem_WhenEmptyTitle_ShouldThrowArgumentException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var item = new Item();
            item.Title = "";
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }
    
[TestMethod]
    public void CreateItem_WhenTitleLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string longer = new string('a', 121);
        var Ex2 = Assert.ThrowsException<ArgumentException>(() => item.Title = longer);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres.", Ex2.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenMarcaIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.Brand = "";
        Assert.AreEqual("", item.Brand);

        item.Brand = null;
        Assert.AreEqual(null, item.Brand);
    }

    [TestMethod]
    public void CreateItem_WhenMarcaLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();
        string longstr = new string('a', 61);
        var ex = Assert.ThrowsException<ArgumentException>(() => item.Brand = longstr);
        Assert.AreEqual("La marca debe tener entre 1 y 60 caracteres.", ex.Message);
    }
    
    [TestMethod]
    public void createItem_WhenModeloIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.Model = "";
        Assert.AreEqual("", item.Model);

        item.Model = null;
        Assert.AreEqual(null, item.Model);
    }

    [TestMethod]
    public void CreateItem_WhenModeloLengthIsOutOfRange_ShouldThrowArgumentException()
{
    var item = new Item();
    string longstr = new string('a', 61);
    var ex = Assert.ThrowsException<ArgumentException>(() => item.Model = longstr);
    Assert.AreEqual("El modelo debe tener entre 1 y 60 caracteres.", ex.Message);
}
    
    [TestMethod]
    public void CreateItem_WhenEmptyDescription_ShouldThrowArgumentException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var item = new Item();
            item.Description = "";
        });
        Assert.AreEqual("La Descripción no puede estar vacía.", ex.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenDescriptionLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string longer = new string('a', 401);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.Description = longer);
        Assert.AreEqual("La Descripción debe tener entre 1 y 400 caracteres.", ex2.Message);
    }
    
    [TestMethod]
    public void createItem_WhenCategoryIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.Category = "";
        Assert.AreEqual("", item.Category);

        item.Category = null;
        Assert.AreEqual(null, item.Category);
    }
    
    [TestMethod]
    public void CreateItem_WhenCategoryLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string longer = new string('a', 41);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.Category = longer);
        Assert.AreEqual("La Categoria debe tener entre 1 y 40 caracteres.", ex2.Message);
    }
    
    [TestMethod]
    public void createItem_WhenCatalogIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.Catalog = "";
        Assert.AreEqual("", item.Catalog);

        item.Catalog = null;
        Assert.AreEqual(null, item.Catalog);
    }
        
    [TestMethod]
    public void CreateItem_WhenCatalogLengthIsOutOfRange_ShouldThrowArgumentException()
    {
        var item = new Item();

        string longer = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => item.Catalog = longer);
        Assert.AreEqual("El catalogo debe de tener entre 1 y 120 caracteres", ex2.Message);
    }
}