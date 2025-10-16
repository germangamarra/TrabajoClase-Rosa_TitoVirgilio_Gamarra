using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class DeteccionRepositoryTest
{
    [TestMethod]
    public void SaveDetection_ShouldAddElement()
    {
        var repo = new DeteccionRepository();
        var resultado = new DeteccionResultado(/* inicializa con datos válidos */);

        repo.SaveDetection(resultado);

        Assert.IsTrue(repo.GetAllDetects().Contains(resultado));
    }

    [TestMethod]
    public void DeleteDetection_ShouldRemoveElement()
    {
        var repo = new DeteccionRepository();
        var resultado = new DeteccionResultado(/* inicializa con datos válidos */);
        repo.SaveDetection(resultado);

        repo.DeleteDetection(resultado);

        Assert.IsFalse(repo.GetAllDetects().Contains(resultado));
    }

    [TestMethod]
    public void CleanDetect_ShouldRemoveAllElements()
    {
        var repo = new DeteccionRepository();

        var resultado1 = new DeteccionResultado
        {
            Catalogo = new Catalog("Cat1", "Desc1"),
            Item1 = new Item { Id = 1 },
            Item2 = new Item { Id = 2 },
            J_Titulo = 0.8,
            J_Desc = 0.7,
            Marca_Eq = 1,
            Modelo_Eq = 2,
            Score = 0.85
        };

        var resultado2 = new DeteccionResultado
        {
            Catalogo = new Catalog("Cat2", "Desc2"),
            Item1 = new Item { Id = 3 },
            Item2 = new Item { Id = 4 },
            J_Titulo = 0.6,
            J_Desc = 0.5,
            Marca_Eq = 3,
            Modelo_Eq = 4,
            Score = 0.65
        };

        repo.SaveDetection(resultado1);
        repo.SaveDetection(resultado2);

        repo.CleanDetect();

        Assert.AreEqual(0, repo.GetAllDetects().Count);
    }

}
