namespace Domain.Tests;
using Domain;
[TestClass]
public class CatalogoTests
{
    [TestMethod]
    public void CreateCatalogo_WhenValidParameters_ShouldCreateCatalogo()
    {
        //Act
        Catalogo catalogo = new Catalogo();
        //Arrange
        catalogo.titulo = "titulo";
        catalogo.descripcion = "";
        //Asserts
        Assert.AreEqual("titulo", catalogo.titulo);
        Assert.AreEqual("", catalogo.descripcion);
    }

    [TestMethod]
    public void CreateCatalogo_WhenEmptyTitle_ShouldThrowException()
    {
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var catalogo = new Catalogo();
            catalogo.titulo = "";
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenTitleLengthIsOutRange_ShouldThrowException()
    {
        var catalogo = new Catalogo();
            
        string largo = new string('a', 121);
        var ex2 = Assert.ThrowsException<ArgumentException>(() => catalogo.titulo  = largo);
        Assert.AreEqual("El título debe tener entre 1 y 120 caracteres.", ex2.Message);
    }

    [TestMethod]
    public void CreateCatalogo_WhenDescriptionLengthIsOutRange_ShouldThrowException()
    {
        var catalogo = new Catalogo();
        string descripcionLarga = new string('a', 300);
        var exDescripcion = Assert.ThrowsException<ArgumentException>(() => catalogo.descripcion  = descripcionLarga);
        Assert.AreEqual("La descripción debe de tener entre 1 y 400 caracteres.", exDescripcion.Message);
    }
    
}