using Domain;
using Repository;

namespace Services;

public class CatalogService{
    
    private CatalogRepository _catalogRepository;
    private int _internalSequence = 1;

    
    public CatalogService(CatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository;
    }
    
    public bool CreateCatalog(string title, string description)
    {
        if (Exists(title))
        {
            return false; 
        }

        var catalog = new Catalog(title, description);
        _catalogRepository.Add(catalog);
        return true; // creado correctamente
    }

    
    public List<Catalog> GetAllCatalogs()
    {
        return _catalogRepository.GetCatalog();
    }
    
    public void AddCatalog(Catalog catalog)
    {
        _catalogRepository.Add(catalog);
    }
    
    public void DeleteCatalog(string title)
    {
        var catalog = _catalogRepository.FindByTitle(title);
        if (catalog != null)
        {
            _catalogRepository.DeleteCatalog(catalog);
        }
    }
    
    public Catalog GetCatalogByTitle(string title)
    {
        return _catalogRepository.FindByTitle(title);
    }
    
    public bool Exists(string title)
    {
        return _catalogRepository.FindByTitle(title) != null;
    }

    public List<Item> GetAllItemsFromCatalog(Catalog catalogo)
    {
        List<Item> items = new List<Item>();
        catalogo.Items.ForEach(item => items.Add(item));
        return items;
    }
    
 
    public int GetNextItemId(List<int>? takenIds = null)
    {
        int next = _internalSequence;

        if (takenIds != null && takenIds.Any())
        {
            int maxId = Math.Max(takenIds.Max(), _internalSequence);
            next = maxId + 1;
        }

        _internalSequence = next + 1; // incrementa para el próximo ítem
        return next;
    }
    
    public void UpdateItem(Item item)
    {
        var existing = _catalogRepository.GetCatalog().SelectMany(c => c.Items)
                .FirstOrDefault(i => i.Id == item.Id);
        if (existing != null)
        {
            existing.Title = item.Title;
            existing.Model = item.Model;
            existing.Brand = item.Brand;
            existing.Category = item.Category;
            existing.Description = item.Description;
        }
    }

    public void DeleteItem(Item item)
    {
        var catalog = _catalogRepository.GetCatalog().FirstOrDefault(c => c.Items.Contains(item));
        if (catalog != null)
        {
            catalog.Items.Remove(item);
        }
    }

}