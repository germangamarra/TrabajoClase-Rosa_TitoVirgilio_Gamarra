using Domain;

namespace Services;

public class ItemService
{
    
    private readonly DetecDuplicateService _duplicateService;
    public void CreateItem(string title, string brand, string model, string description, string category, Catalog catalog)
    {
        var item = new Item
        {
            Title = title,
            Brand = brand,
            Model = model,
            Description = description,
            Category = category,
            Catalog = catalog,
            NonCanon = false,
            InCluster = false
        };
        item.Catalog = catalog;
        catalog.AddItem(item);  
    }

    public List<Item> GetAllItems(Catalog catalog)
    {
        return catalog.GetItems();
    }

    public Item GetItemById(Catalog catalog, int id)
    {
        if (catalog == null)        throw new ArgumentException("El catálogo no puede ser nulo.");
        return catalog.GetItemById(id);
    }
    
        public void AddItemOnCatalog(Catalog catalog, Item item)
        {
            if (catalog == null)
                throw new ArgumentException("El catálogo no puede ser nulo.");

            if (item == null)
                throw new ArgumentException("El ítem no puede ser nulo.");

            item.Catalog = catalog; 
            catalog.AddItem(item);  
            
         
           
        }


}

