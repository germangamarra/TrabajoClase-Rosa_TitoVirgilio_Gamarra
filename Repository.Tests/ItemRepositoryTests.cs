using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
using Repository;
namespace Repository.Tests;



[TestClass]
public class ItemRepositoryTests
{

    [TestMethod]
    public void ItemRepository_Add()
    {
        var repo = new ItemRepository();
        var item = new Item();
        repo.Add(item);
        Assert.IsTrue(repo.GetItems().Contains(item));
    }

    [TestMethod]
    public void ItemRepository_Remove()
    {
        var repo = new ItemRepository();
        var item = new Item();
        repo.Delete(item);
        Assert.IsFalse(repo.GetItems().Contains(item));
    }

    [TestMethod]
    public void ItemRepository_GetItems()
    {
        var repo = new ItemRepository();
        var item = new Item();
        repo.Add(item);
        var items = repo.GetItems();
        Assert.IsTrue(items.Contains(item));
    }

    [TestMethod]
    public void ItemRepository_FindItemCorrectly()
    {
        var repo = new ItemRepository();
        var item = new Item { Id = 1 };
        repo.Add(item);

        var found = repo.FindById(1);

        Assert.IsNotNull(found);
        Assert.AreEqual(item, found);
    }
}




}