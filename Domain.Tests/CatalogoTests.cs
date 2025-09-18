namespace Domain.Tests;
using Domain;
[TestClass]
public class CatalogoTests
{
    [TestMethod]
    public void CreateCatalogo_WhenValidParameters_ShouldCreateCatalogo()
    {
        //Act
        Catalogo catalog = new Catalogo("titulo", "descripcion");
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
            var catalog = new Catalogo("","");
            catalog.Title = "";
            
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenTitleLengthIsOutRange_ShouldThrowException()
    {
        var catalog = new Catalogo("","");
            
        string longstr = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => catalog.Title  = longstr);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres.", ex2.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenDescriptionLengthIsOutRange_ShouldThrowException()
    {
        var catalog = new Catalogo("","");
        string descriptionLong = new string('a', 403);
        var exDescription = Assert.ThrowsException<ArgumentException>(() => catalog.Description  = descriptionLong);
        Assert.AreEqual("La descripción debe de tener entre 1 y 400 caracteres.", exDescription.Message);
    }
    
}