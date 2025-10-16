namespace Domain.Tests;
using Domain;

[TestClass]
public class DeteccionResultadoTests
{
    [TestMethod]
    public void Classification_ShouldBeSuggestedDuplicate()
    {
        var dr = new DeteccionResultado { Score = 0.8 };
        Assert.AreEqual("Duplicado sugerido", dr.Clasificacion);
    }

    [TestMethod]
    public void Classification_ShouldBePossibleDuplicate()
    {
        var dr = new DeteccionResultado { Score = 0.65 };
        Assert.AreEqual("Posible duplicado", dr.Clasificacion);
    }

    [TestMethod]
    public void Classification_ShouldBeNoRelation()
    {
        var dr = new DeteccionResultado { Score = 0.5 };
        Assert.AreEqual("Sin relación", dr.Clasificacion);
    }

    [TestMethod]
    [ExpectedException(typeof(NotImplementedException))]
    public void Classification_Set_ShouldThrowException()
    {
        var dr = new DeteccionResultado();
        dr.Clasificacion = "something";
    }

    [TestMethod]
    public void Equals_ShouldReturnTrueWhenEqual()
    {
        var catalog = new Catalog("Cat1", "Desc1");
        var item1 = new Item { Id = 1 };
        var item2 = new Item { Id = 2 };

        var dr1 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2
        };

        var dr2 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2
        };

        Assert.IsTrue(dr1.Equals(dr2));
    }

    [TestMethod]
    public void Equals_ShouldReturnFalseWhenDifferent()
    {
        var catalog1 = new Catalog("Cat1", "Desc1");
        var catalog2 = new Catalog("Cat2", "Desc2");
        var item1 = new Item { Id = 1 };
        var item2 = new Item { Id = 2 };

        var dr1 = new DeteccionResultado
        {
            Catalogo = catalog1,
            Item1 = item1,
            Item2 = item2
        };

        var dr2 = new DeteccionResultado
        {
            Catalogo = catalog2,
            Item1 = item1,
            Item2 = item2
        };

        Assert.IsFalse(dr1.Equals(dr2));
    }

    [TestMethod]
    public void GetHashCode_ShouldBeEqualForEqualObjects()
    {
        var catalog = new Catalog("Cat1", "Desc1");
        var item1 = new Item { Id = 1 };
        var item2 = new Item { Id = 2 };

        var dr1 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2
        };

        var dr2 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2
        };

        Assert.AreEqual(dr1.GetHashCode(), dr2.GetHashCode());
    }

    [TestMethod]
    public void Equals_ShouldCompareDifferentObjectsProperly()
    {
        var catalog = new Catalog("Cat1", "Desc1");
        var item1 = new Item { Id = 1 };
        var item2 = new Item { Id = 2 };

        var result1 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2,
            J_Titulo = 1.0,
            J_Desc = 2.0,
            Marca_Eq = 3,
            Modelo_Eq = 4,
            Score = 0.85
        };

        var result2 = new DeteccionResultado
        {
            Catalogo = catalog,
            Item1 = item1,
            Item2 = item2,
            J_Titulo = 1.0,
            J_Desc = 2.0,
            Marca_Eq = 3,
            Modelo_Eq = 4,
            Score = 0.85
        };

        var result3 = new DeteccionResultado
        {
            Catalogo = new Catalog("Cat2", "Desc2"),
            Item1 = new Item { Id = 3 },
            Item2 = new Item { Id = 4 },
            J_Titulo = 0.5,
            J_Desc = 0.6,
            Marca_Eq = 7,
            Modelo_Eq = 8,
            Score = 0.15
        };

        Assert.IsTrue(result1.Equals(result1)); // same object
        Assert.IsTrue(result1.Equals(result2)); // same data
        Assert.IsFalse(result1.Equals(result3)); // different data
        Assert.IsFalse(result1.Equals(null)); // null
        Assert.IsFalse(result1.Equals("different type")); // different type
    }

    [TestMethod]
    public void NumericProperties_ShouldAssignAndReadCorrectly()
    {
        var result = new DeteccionResultado();
        result.J_Titulo = 1.0;
        result.J_Desc = 2.0;
        result.Marca_Eq = 3;
        result.Modelo_Eq = 4;

        Assert.AreEqual(1.0, result.J_Titulo);
        Assert.AreEqual(2.0, result.J_Desc);
        Assert.AreEqual(3, result.Marca_Eq);
        Assert.AreEqual(4, result.Modelo_Eq);
    }
}