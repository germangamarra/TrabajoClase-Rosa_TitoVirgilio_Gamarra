using System.Collections.Immutable;
using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class CatalogService
{
    
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;
    private DeteccionRepository _repoDuplicados = new DeteccionRepository();
    private CatalogRepository _catalogRepository;
    private ItemRepository _itemRepository;
    private int _internalSequence = 1;
    
    public CatalogService(CatalogRepository catalogRepository, AuditService auditService, SessionManager sessionManager)
    {
        _catalogRepository = catalogRepository;
        _auditService = auditService;
        _sessionManager = sessionManager;
    }
    
    public void AddItemToCatalog(string title, string brand, string model, string description, string category, string catalog)
    {
        Catalog c = _catalogRepository.FindByTitle(catalog);
        var item = new Item
        {
            Title = title,
            Brand = brand,
            Model = model,
            Description = description,
            Category = category,
            Catalog = c,
            NonCanon = false,
            InCluster = false
        };
        c.AddItem(item);
        _auditService.Registrar(
            _sessionManager.GetCurrentUserEmail(),
            "Alta de ítem",
            $"Se agregó el ítem '{title}' al catálogo '{catalog}'."
        );
    }
    public bool CreateCatalog(string title, string description)
    {
        if (Exists(title))
        {
            return false; 
        }

        var catalog = new Catalog(title, description);
        _catalogRepository.Add(catalog);
        return true; 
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
    public List<Catalog> GetAllCatalogsEntity()
    { 
        return _catalogRepository.GetCatalog();
    }
    public void AddCatalog(Catalog catalog)
    {
        _catalogRepository.Add(catalog);
    }
    public void AddCatalog(string title, string description)
    {
        Catalog c = new Catalog(title, description);
        _catalogRepository.Add(c);
    }
    
    public void DeleteCatalog(string title)
    {
        var catalog = _catalogRepository.FindByTitle(title);
        if (catalog != null)
        {
            _catalogRepository.DeleteCatalog(catalog);
        }
    }
    
    public CatalogDTO GetCatalogByTitle(string title)
    {
        Catalog c = _catalogRepository.FindByTitle(title);
        CatalogDTO dto = new CatalogDTO();
        dto.Title = c.Title;
        dto.Description = c.Description;
        dto.Items = GetAllItemsFromCatalog(c);
        dto.Clusters = GetCatalogClustersByTitle(title);
        return dto;
    }

    public Catalog GetCatalogByTitleEntity(string title)
    {
        return _catalogRepository.FindByTitle(title);
    }

    public bool Exists(string title)
    {
        return _catalogRepository.FindByTitle(title) != null;
    }

    public List<ClusterDTO> GetCatalogClustersByTitle(string selectedTitle)
{
   
    Catalog catalog = _catalogRepository.FindByTitle(selectedTitle);

    if (catalog == null)
        return new List<ClusterDTO>(); 
    
    List<ClusterDTO> clusterDtos = new List<ClusterDTO>();

    foreach (var cluster in catalog.Clusters)
    {
        var clusterDto = new ClusterDTO
        {
            _canonical = new ItemDTO
            {
                id = cluster.CanonicalItem?.Id ?? 0,
                Title = cluster.CanonicalItem?.Title,
                Brand = cluster.CanonicalItem?.Brand,
                Model = cluster.CanonicalItem?.Model,
                Description = cluster.CanonicalItem?.Description,
                Category = cluster.CanonicalItem?.Category,
                NonCanon = cluster.CanonicalItem?.NonCanon ?? false,
                InCluster = cluster.CanonicalItem?.InCluster ?? false,
                Catalog = new CatalogDTO
                {
                    Title = catalog.Title,
                    Description = catalog.Description
                }
            },
            _items = cluster.ClusterItems.Select(i => new ItemDTO
            {
                id = i.Id,
                Title = i.Title,
                Brand = i.Brand,
                Model = i.Model,
                Description = i.Description,
                Category = i.Category,
                NonCanon = i.NonCanon,
                InCluster = i.InCluster,
                Catalog = new CatalogDTO
                {
                    Title = catalog.Title,
                    Description = catalog.Description
                }
            }).ToList(),
            _catalog = new CatalogDTO
            {
                Title = catalog.Title,
                Description = catalog.Description
            }
        };

        clusterDtos.Add(clusterDto);
    }

    return clusterDtos;
}

    public List<ItemDTO> GetAllItemsFromCatalog(CatalogDTO catalogo)
    {
        Catalog c = _catalogRepository.FindByTitle(catalogo.Title);
        List<Item> items = c.Items;
        List<ItemDTO> itemsDTO = new List<ItemDTO>();
        foreach (var i in items)
        {
            ItemDTO itemDTO = new ItemDTO
            {
                id = i.Id,
                Title = i.Title,
                Brand = i.Brand,
                Model = i.Model,
                Description = i.Description,
                Category = i.Category,
                NonCanon = i.NonCanon,
                InCluster = i.InCluster,
            };
            itemsDTO.Add(itemDTO);
            
        }
        return itemsDTO;
    }
    public List<ItemDTO> GetAllItemsFromCatalog(Catalog catalogo)
    {
        List<Item> items = catalogo.Items;
        List<ItemDTO> itemsDTO = new List<ItemDTO>();
        foreach (var item in items)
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

        _internalSequence = next + 1; 
        return next;
    }
    
    public void UpdateItem(ItemDTO item)
    {
        var existing = _catalogRepository.GetCatalog()
            .SelectMany(c => c.Items)
            .FirstOrDefault(i => i.Id == item.id);

        
            existing.Title = item.Title;
            existing.Model = item.Model;
            existing.Brand = item.Brand;
            existing.Category = item.Category;
            existing.Description = item.Description;

            _auditService.Registrar(
                _sessionManager.GetCurrentUserEmail(),
                "Edición de ítem",
                $"Se editó el ítem '{existing.Title}' del catálogo '{item.Catalog.Title}'."
            );
        
        
    }

    public void DeleteItem(ItemDTO itemDto)
    {
       
            var catalog = GetCatalogByTitleEntity(itemDto.Catalog.Title);
            var item = catalog.Items.FirstOrDefault(i => i.Id == itemDto.id);

            
            
                catalog.Items.Remove(item);

                _auditService.Registrar(
                    _sessionManager.GetCurrentUserEmail(),
                    "Eliminación de ítem",
                    $"Se eliminó el ítem '{item.Title}' del catálogo '{catalog.Title}'."
                );
              
        
    }
    

}