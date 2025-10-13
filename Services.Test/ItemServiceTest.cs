using Domain;

namespace Services.Test;
using Services;
using Repository;

[TestClass]
public class ItemServiceTest
{
    

    [TestMethod]
    public void CreateItem_ShouldAddToRepository()
    {
        var catalog = new Catalog("Catálogo Principal", "MarcaX");
        var service = new ItemService();
        
        string title = "Smartwatch";
        string brand = "FitTech";
        string model = "FT100";
        string description = "Reloj inteligente con GPS";
        string category = "Tecnología";
        
        service.CreateItem(title, brand, model, description, category, catalog);
        var items = service.GetAllItems(catalog);            
        Assert.AreEqual(1, items.Count);            
        Assert.AreEqual("Smartwatch", items[0].Title);
        
    }

    [TestMethod]
    public void GetItemById_ShouldReturnCorrectItem()
    {
        var catalog = new Catalog("Catálogo Principal", "MarcaX");
        var service = new ItemService();
        var item = new Item
        {
            Title = "Auriculares",
            Brand = "SoundPro",
            Model = "Auriculares",
            Description = "Auriculares con cancelacion",
            Category = "Audio"
        };
        
        service.AddItemOnCatalog(catalog, item);
        var foundItem = service.GetItemById(catalog, item.Id);
        
        Assert.IsNotNull(foundItem);
        Assert.AreEqual(item.Title, foundItem.Title);            
        Assert.AreEqual("SoundPro", foundItem.Brand);


    }
    

    
}





    