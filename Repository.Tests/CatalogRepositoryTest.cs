using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class CatalogRepositoryTest
{
    [TestMethod]
    public void Catalog_ShouldAddCorrectly()
    {
        var repository = new CatalogRepository();
        var catalog = new Catalog(
            "Electronics",
            "All kinds of electronic items"
        );



    }
}