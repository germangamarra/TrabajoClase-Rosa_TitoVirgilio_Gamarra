namespace Domain.Tests;

using System;
using Domain;

[TestClass]
public class ItemTests
{
    [TestMethod]
    public void CreateItem_WhenValidParameters_ShouldCreateItem()
    {
        // Arrange
        Item item = new Item();
        var catalogo = new Catalog("Título", "Descripción");

        // Act
        item.Title = "titulo";
        item.Brand = "";
        item.Model = "";
        item.Description = "obligatoria";
        item.Category = "";
        item.Catalog = catalogo;

        // Nuevos atributos
        item.Price = 199.99;
        item.Stock = 0;
        item.Image = Convert.ToBase64String(new byte[] { 1, 2, 3 });

        // Assert
        Assert.IsTrue(item.Id > 0);
        Assert.AreEqual("titulo", item.Title);
        Assert.AreEqual("", item.Brand);
        Assert.AreEqual("", item.Model);
        Assert.AreEqual("obligatoria", item.Description);
        Assert.AreEqual("", item.Category);
        Assert.AreEqual(199.99, item.Price);
        Assert.AreEqual(0, item.Stock);
        Assert.AreEqual(Convert.ToBase64String(new byte[] { 1, 2, 3 }), item.Image);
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
    public void CreateItem_WithValidCatalog_ShouldAssignCatalog()
    {
        var catalog = new Catalog("Título válido", "Descripción válida");
        var item = new Item();
        item.Catalog = catalog;
        Assert.AreEqual(catalog, item.Catalog);
    }

    [TestMethod]
    public void CreateItem_WithNullCatalog_ShouldThrowArgumentException()
    {
        var item = new Item();
        var ex = Assert.ThrowsException<ArgumentException>(() => item.Catalog = null);
        Assert.AreEqual("El catálogo es obligatorio.", ex.Message);
    }
    [TestMethod]
    public void CreateItem_WhenValidPrice_ShouldAssignPrice()
    {
        var item = new Item();
        item.Price = 1.0;
        Assert.AreEqual(1.0, item.Price);
    }

    [TestMethod]
    public void CreateItem_WhenZeroOrNegativePrice_ShouldThrowArgumentException()
    {
        var item = new Item();

        var ex0 = Assert.ThrowsException<ArgumentException>(() => item.Price = 0.0);
        Assert.AreEqual("El precio debe ser mayor que 0.", ex0.Message);

        var exNeg = Assert.ThrowsException<ArgumentException>(() => item.Price = -10.0);
        Assert.AreEqual("El precio debe ser mayor que 0.", exNeg.Message);
    }
    

    [TestMethod]
    public void CreateItem_WhenValidStock_ShouldAssignStock()
    {
        var item = new Item();
        item.Stock = 0;
        Assert.AreEqual(0, item.Stock);

        item.Stock = 25;
        Assert.AreEqual(25, item.Stock);
    }

    [TestMethod]
    public void CreateItem_WhenNegativeStock_ShouldThrowArgumentException()
    {
        var item = new Item();
        var ex = Assert.ThrowsException<ArgumentException>(() => item.Stock = -1);
        Assert.AreEqual("El stock debe ser mayor o igual que 0.", ex.Message);
    }
    
    [TestMethod]
    public void CreateItem_WhenImageIsNullOrEmpty_ShouldAllow()
    {
        var item = new Item();
        item.Image = null;
        Assert.IsNull(item.Image);

        item.Image = "";
        Assert.AreEqual("", item.Image);
    }

    [TestMethod]
    public void CreateItem_WhenImageIsValidBase64_ShouldAssign()
    {
        var item = new Item();
        var base64 = Convert.ToBase64String(new byte[] { 10, 20, 30, 40 });
        item.Image = base64;
        Assert.AreEqual(base64, item.Image);
    }

    [TestMethod]
    public void CreateItem_WhenImageIsNotBase64_ShouldThrowArgumentException()
    {
        var item = new Item();
        var ex = Assert.ThrowsException<ArgumentException>(() => item.Image = "no-es-base64!!");
        Assert.AreEqual("La imagen debe estar en formato Base64.", ex.Message);
    }
}