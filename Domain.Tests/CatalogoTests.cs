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
            catalogo.titulo = "titulo";
        });
        Assert.AreEqual("El título no puede estar vacío.", ex.Message);
    }
    
    
    
}