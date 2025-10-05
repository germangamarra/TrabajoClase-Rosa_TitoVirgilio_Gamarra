using Domain;

namespace Services;

public class ItemService
{
    public void CreateItem(string title, string brand, string model, string description, string category, Catalog catalog)
    {
        var item = new Item
        {
            Title = title,
            Brand = brand,
            Model = model,
            Description = description,
            Category = category
        };
        catalog.AddItem(item);
    }

    public List<Item> GetAllItems(Catalog catalog)
    {
        return catalog.GetItems();
    }

    public void AddItemOnCatalog(Catalog catalog, Item item)
    {
        
    }
    
}