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
        repo.delete(item);
        Assert.IsFalse(repo.GetItems().Contains(item));
    }
    
    
        
    
    
}