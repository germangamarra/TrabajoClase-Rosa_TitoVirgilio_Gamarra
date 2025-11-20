using Microsoft.VisualStudio.TestTools.UnitTesting;
using Repository.Tests.ContextFactory;

namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class DeteccionRepositoryTest
{
    private SqlContext sqlContext;
    private DeteccionRepository repo;

    [TestInitialize]
    public void Setup()
    {
        sqlContext = SqlContextFactory.CreateInMemoryContext(); 
        repo = new DeteccionRepository(sqlContext);
    }

    [TestCleanup]
    public void Cleanup()
    {
        try { sqlContext.Database.EnsureDeleted(); } catch { }
        sqlContext.Dispose();
        sqlContext = null;
        repo = null;
    }

    [TestMethod]
    public void SaveDetection_ShouldAddElement()
    {
        var catalogo = new Catalog("CatA", "DescA");
        sqlContext.Catalogs.Add(catalogo);

        var item1 = new Item { Title="A", Description="A", Catalog=catalogo };
        var item2 = new Item { Title="B", Description="B", Catalog=catalogo };
        sqlContext.Items.AddRange(item1, item2);
        sqlContext.SaveChanges();

        var resultado = new DetecResult
        {
            Catalogo = catalogo,
            Item1 = item1,
            Item2 = item2,
            J_Titulo = 0.9,
            J_Desc = 0.8,
            Marca_Eq = 1,
            Modelo_Eq = 0,
            Score = 0.95
        };

        repo.SaveDetection(resultado);
        
        var saved = repo.GetAllDetects().First();

        Assert.AreEqual(item1.Id, saved.Item1Id);
        Assert.AreEqual(item2.Id, saved.Item2Id);
        Assert.AreEqual(catalogo.Id, saved.CatalogoId);
        Assert.AreEqual(0.95, saved.Score);
    }
    
    [TestMethod]
    public void DeleteDetection_ShouldRemoveElement()
    {
        
        var resultado = new DetecResult
        {
            Catalogo = new Catalog("CatB", "DescB"),
            Item1 = new Item { Id = 3 },
            Item2 = new Item { Id = 4 },
            J_Titulo = 0.7,
            J_Desc = 0.6,
            Marca_Eq = 0,
            Modelo_Eq = 1,
            Score = 0.7
        };
        repo.SaveDetection(resultado);

        repo.DeleteDetection(resultado);

        Assert.IsFalse(repo.GetAllDetects().Contains(resultado));
    }

    [TestMethod]
    public void CleanDetect_ShouldRemoveAllElements()
    {

        var resultado1 = new DetecResult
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

        var resultado2 = new DetecResult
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
