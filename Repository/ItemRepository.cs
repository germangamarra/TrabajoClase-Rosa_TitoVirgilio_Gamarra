using Domain;

namespace Repository;

public class ItemRepository
{
    private List<Item> _items;
    
    public List<Item> GetItems()
    {
        return _items;
    }
    
    public ItemRepository()
    {
        _items = new List<Item>();
    }
    
    
    public void Add(Item item)
    {
        _items.Add(item);
    }
    
    public void Delete(Item item)
    {
        _items.Remove(item);
    }

    public Item? FindById(int id)
    {
        return _items.FirstOrDefault(i => i.Id == id);
    }
    
    
}