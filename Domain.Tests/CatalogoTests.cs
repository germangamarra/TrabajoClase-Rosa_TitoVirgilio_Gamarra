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
}