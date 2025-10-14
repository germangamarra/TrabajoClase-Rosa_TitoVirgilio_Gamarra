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

    public List<ItemDTO> GetAllItems(Catalog catalog)
    {
        List<Item> list =catalog.GetItems();
        List<ItemDTO> ret = new List<ItemDTO>();
        foreach (var item in list)
        {
            ItemDTO itemDTO = new ItemDTO
            {
                Title = item.Title,
                Brand = item.Brand,
                Model = item.Model,
                Description = item.Description,
                Category = item.Category
            };
            ret.Add(itemDTO);
        }

        return ret;
    }

    public ItemDTO GetItemById(Catalog catalog, int id)
    {
        if (catalog == null)        throw new ArgumentException("El catálogo no puede ser nulo.");
        Item i = catalog.GetItemById(id);
        ItemDTO itemDTO = new ItemDTO
        {
            Title = i.Title,
            Brand = i.Brand,
            Model = i.Model,
            Description = i.Description,
            Category = i.Category
        };
        return itemDTO;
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

