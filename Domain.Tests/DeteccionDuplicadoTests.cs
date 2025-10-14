namespace Domain.Tests;
using Domain;

[TestClass]
public class DeteccionDuplicadosTests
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
        var OriginalText = "producto! @tecnologico #2025";
        var expectedText = "producto   tecnologico  2025";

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
    
    
    [TestMethod]
    public void jaccardSimilarity_ShouldCalculateCorrectly()
    {
        var tokens1 = new List<string> { "iphone", "13", "pro", "max" };
        var tokens2 = new List<string> { "iphone", "13", "mini" };
        var expectedSimilarity = 0.4; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.JaccardSimilarity(tokens1, tokens2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }
    
    [TestMethod]
    public void jaccardSimilarity_IdenticalLists_ShouldReturnOne()
    {
        var tokens1 = new List<string> { "iphone", "13", "pro", "max" };
        var tokens2 = new List<string> { "iphone", "13", "pro", "max" };
        var expectedSimilarity = 1.0; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.JaccardSimilarity(tokens1, tokens2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }
    
    [TestMethod]
    public void jaccardSimilarity_NoCommonTokens_ShouldReturnZero()
    {
        var tokens1 = new List<string> { "iphone", "13", "pro", "max" };
        var tokens2 = new List<string> { "samsung", "galaxy", "note" };
        var expectedSimilarity = 0.0; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.JaccardSimilarity(tokens1, tokens2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }
    
    [TestMethod]
    public void jaccardSimilarity_EmptyLists_ShouldReturnZero()
    {
        var tokens1 = new List<string> { };
        var tokens2 = new List<string> { };
        var expectedSimilarity = 0.0; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.JaccardSimilarity(tokens1, tokens2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }
    
    [TestMethod]
    
    public void brand_similarity_ShouldCalculateCorrectly()
    {
        var brand1 = "Apple Inc.";
        var brand2 = "apple";
        var expectedSimilarity = 1.0; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.BrandSimilarity(brand1, brand2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }

    [TestMethod]
    public void brand_similarity_DifferentBrands_ShouldReturnZero()
    {
        var brand1 = "Apple Inc.";
        var brand2 = "Samsung";
        var expectedSimilarity = 0.0;
        var detector = new DeteccionDuplicado();
        var result = detector.BrandSimilarity(brand1, brand2);
        Assert.AreEqual(expectedSimilarity, result);
    }

    [TestMethod]
    
    public void model_similarity_ShouldCalculateCorrectly()
    {
        var model1 = "iphone 13 PRo Max";
        var model2 = "iphone 13 pro max";
        var expectedSimilarity = 1; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.ModelSimilarity(model1, model2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }
    
    [TestMethod]
    public void model_similarity_DiferentModels()
    {
        var model1 = "Iphone 13";
        var model2 = "iphone 13 pro max";
        var expectedSimilarity = 0; 
        var detector = new DeteccionDuplicado();
        
        var result = detector.ModelSimilarity(model1, model2);
        
        Assert.AreEqual(expectedSimilarity, result);
    }

    [TestMethod]
    public void ScoreItems_ShouldCalculateCorrectly()
    {
        // Arrange
        var detector = new DeteccionDuplicado();

        double jaccardTitle = 0.8; 
        double jaccardDesc  = 0.5;  
        int eqBrand = 1;             
        int eqModel = 0;             

        double expectedScore = 0.635;

        // Act
        double actualScore = detector.ScoreItems(jaccardTitle, jaccardDesc, eqBrand, eqModel);

        // Assert
        Assert.AreEqual(expectedScore, actualScore, 0.0001, "El score calculado no coincide con el esperado");
    }
    
    [TestMethod]
    public void SameItem_ShouldReturnHighScore()
    {
        var itemA = new Item { Title = "iPhone 13 Pro Max", Description = "Latest Apple smartphone", Brand = "Apple", Model = "iPhone 13 Pro Max" };
        var itemB = new Item { Title = "iPhone 13 Pro Max", Description = "Latest Apple smartphone", Brand = "Apple", Model = "iPhone 13 Pro Max" };

        var detector = new DeteccionDuplicado();
        var (resultA, resultB, classification, titleSim, descSim, brandSim, modelSim, score) = detector.DeteccionDuplicados(itemA, itemB);

        Assert.AreEqual("Duplicado sugerido", classification);
        Assert.AreEqual(1.0, titleSim);
        Assert.AreEqual(1.0, descSim);
        Assert.AreEqual(1, brandSim);
        Assert.AreEqual(1, modelSim);
        Assert.AreEqual(1.0, score);
    }
}