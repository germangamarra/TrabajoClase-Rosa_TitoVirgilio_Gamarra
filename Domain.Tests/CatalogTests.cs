namespace Domain.Tests;
using Domain;
[TestClass]
public class CatalogTests
{
    [TestMethod]
    public void CreateCatalogo_WhenValidParameters_ShouldCreateCatalogo()
    {
        //Act
        Catalog catalog = new Catalog("titulo", "descripcion");
        //Arrange
        catalog.Title = "titulo";
        catalog.Description = "";
        //Asserts
        Assert.AreEqual("titulo", catalog.Title);
        Assert.AreEqual("", catalog.Description);
    }

    [TestMethod]
    public void CreateCatalogo_WhenEmptyTitle_ShouldThrowException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var catalog = new Catalog("","");
            catalog.Title = "";
            
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenTitleLengthIsOutRange_ShouldThrowException()
    {
        var catalog = new Catalog("tituloValido","");
            
        string longstr = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => catalog.Title  = longstr);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres.", ex2.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenDescriptionLengthIsOutRange_ShouldThrowException()
    {
        var catalog = new Catalog("tituloValido","");
        string descriptionLong = new string('a', 403);
        var exDescription = Assert.ThrowsException<ArgumentException>(() => catalog.Description  = descriptionLong);
        Assert.AreEqual("La descripción debe de tener entre 1 y 400 caracteres.", exDescription.Message);
    }
    
    [TestMethod]
    public void SetDescription_WhenNull_ShouldNotThrow()
    {
        var catalog = new Catalog("tituloValido", "desc");
        catalog.Description = null;
        Assert.IsNull(catalog.Description);
    }

    [TestMethod]
    public void AddItem_ShouldAddItemToCatalog()
    {
        var catalog = new Catalog("titulo", "desc");
        var item = new Item { Id = 1, Title = "Monitor" };

        catalog.AddItem(item);

        Assert.AreEqual(1, catalog.GetItems().Count);
        Assert.AreEqual(item, catalog.GetItemById(1));
    }

    [TestMethod]
    public void GetItemById_WhenNotFound_ShouldReturnNull()
    {
        var catalog = new Catalog("titulo", "desc");
        var result = catalog.GetItemById(99);
        Assert.IsNull(result);
    }

    [TestMethod]
    public void Clusters_ShouldBeEmptyInitially()
    {
        var catalog = new Catalog("titulo", "desc");
        Assert.AreEqual(0, catalog.Clusters.Count);
    }

}