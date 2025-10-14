using Domain;
using Repository;
using Services.DTOs;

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

    
    public List<CatalogDTO> GetAllCatalogs()
    { 
        List<Catalog> list = _catalogRepository.GetCatalog();
        List<CatalogDTO> catalogDtos = new List<CatalogDTO>();
        foreach (var c in list)
        {
            foreach (var itemDto in GetAllItemsFromCatalog(c))
            {

            }

            CatalogDTO dto = new CatalogDTO
            {
                Title = c.Title,
                Description = c.Description

            };
            catalogDtos.Add(dto);
        
        }

        return catalogDtos;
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

    public List<ItemDTO> GetAllItemsFromCatalog(Catalog catalogo)
    {
        List<Item> items = new List<Item>();
        List<ItemDTO> itemsDTO = new List<ItemDTO>();
        foreach (var item in itemsDTO)
        {
            ItemDTO itemDTO = new ItemDTO
            {
                Title = item.Title,
                Brand = item.Brand,
                Model = item.Model,
                Description = item.Description,
                Category = item.Category
            };
            itemsDTO.Add(itemDTO);
            
        }
        return itemsDTO;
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
}