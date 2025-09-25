namespace Domain.Tests;
using Domain;
[TestClass]
public class DeteccionDuplicadoTests
{
    [TestMethod]
    public void CovertToLowercase_ShouldConvertCorrectly()
    {
        //Arrange
        var OriginalText = "Producto TECNOLÓGICO 2025";
        var expectedText = "producto tecnológico 2025";
        var detector = new DeteccionDuplicado();
        
        //Act
        var result = detector.ConvertLowercase(OriginalText);
        
        //Asert
        Assert.AreEqual(expectedText, result);
    }

    
    [TestMethod]
    public void RemoveAccents_ShouldRemoveCorrectly()
    {
        var OriginalText = "Producto TECNOLÓGICO 2025";
        var expectedText = "Producto TECNOLOGICO 2025";
        
        var detector = new DeteccionDuplicado();
        //Act
        var result = detector.RemoveAccents(OriginalText);
        
        //Asert
        Assert.AreEqual(expectedText, result);
    }

    [TestMethod]
    public void ReplaceNonAlphanumeric_ShouldReplaceCorrectly()
    {
        var OriginalText = "Producto! @tecnologico #2025";
        var expectedText = "Producto   tecnologico  2025";
        
        var detector = new DeteccionDuplicado();
        //Act
        var result = detector.ReplaceNonAlphanumeric(OriginalText);
        
        //Asert
        Assert.AreEqual(expectedText, result);
    }
    
    [TestMethod]
    public void CollapseSpaces_ShouldCollapseCorrectly()
    {
        var OriginalText = "  Producto tecnologico     2025 ";
        var expectedText = "Producto tecnologico 2025";
        
        var detector = new DeteccionDuplicado();
        //Act
        var result = detector.CollapseSpaces(OriginalText);
        
        //Asert
        Assert.AreEqual(expectedText, result);
    
}