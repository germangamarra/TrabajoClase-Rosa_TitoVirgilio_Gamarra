using Microsoft.VisualStudio.TestTools.UnitTesting;
using Domain;
namespace Repository.Tests;
using Repository;

[TestClass]
public class ItemRepositoryTests
{

    [TestMethod]
    public void ItemRepository_Add(Item item,  List<Item> items)
    {
        ItemRepository itemRepository = new ItemRepository();
        itemRepository.Add(item);
        Assert.IsTrue(items.Contains(item));
    }
    
        
    
    
}