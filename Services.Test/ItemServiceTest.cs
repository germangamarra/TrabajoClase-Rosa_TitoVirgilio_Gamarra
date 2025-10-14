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

    [TestMethod]
    public void GetAllItems_ShouldReturnAllItemsInCatalog()
    {
        var catalog = new Catalog("Catálogo Principal", "MarcaX");
        var service = new ItemService();
        var item1 = new Item
        {
            Title = "Tablet",
            Brand = "TabTech",
            Model = "Tab100",
            Description = "Tablet con pantalla HD",
            Category = "Tecnología"
        };
        var item2 = new Item
        {
            Title = "Cámara",
            Brand = "CamPro",
            Model = "Cam200",
            Description = "Cámara digital de alta resolución",
            Category = "Fotografía"
        };
        service.AddItemOnCatalog(catalog, item1);
        service.AddItemOnCatalog(catalog, item2);
        var items = service.GetAllItems(catalog);
        Assert.AreEqual(2, items.Count);
        Assert.AreEqual("Tablet", items[0].Title);
        Assert.AreEqual("Cámara", items[1].Title);
    }
}





    