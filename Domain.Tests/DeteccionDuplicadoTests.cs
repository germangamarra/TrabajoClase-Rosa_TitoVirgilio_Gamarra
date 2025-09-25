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
    
    public void SeparateTextIntoTokens_ShouldTokenizeCorrectly()
    {
        var OriginalText = "iphone 13 pro max";
        var expectedTokens = new List<string> { "iphone", "13", "pro", "max" };
        var detector = new DeteccionDuplicado();
        
        var result = detector.SplitBySpaces(OriginalText);
        
        CollectionAssert.AreEqual(expectedTokens, result);
    }

    [TestMethod]
    public void RemoveShortTokens_ShouldRemoveCorrectly()
    {
        var tokens = new List<string> { "a", "iphone", "x", "13", "pro", "c", "max" };
        var expectedTokens = new List<string> { "iphone", "13", "pro", "max" };
        var detector = new DeteccionDuplicado();
        
        var result = detector.RemoveShortTokens(tokens);
        
        CollectionAssert.AreEqual(expectedTokens, result);
    }
    [TestMethod]
    public void TokenizeText_ShouldTokenizeAndRemoveShortTokensCorrectly()
    {
        var OriginalText = "a iphone x 13 pro c max";
        var expectedTokens = new List<string> { "iphone", "13", "pro", "max" };
        var detector = new DeteccionDuplicado();
        
        var result = detector.TokenizeText(OriginalText);
        
        CollectionAssert.AreEqual(expectedTokens, result);
    }
}