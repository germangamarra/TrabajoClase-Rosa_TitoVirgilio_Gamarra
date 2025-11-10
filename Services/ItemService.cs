using Domain;
using Repository;
using Services.DTOs;
namespace Services;

public class ItemService
{
    
    private readonly CatalogRepository _catalogRepository;
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;


    public ItemService(DetecDuplicateService duplicateService, AuditService auditService, SessionManager session, CatalogRepository catalogRepository)
    {
        _auditService = auditService;
        _catalogRepository = catalogRepository;
    }

    public List<ItemDTO> GetAllItems(CatalogDTO catalogDto)
    {
        if (catalogDto == null)
            throw new ArgumentException("El catálogo no puede ser nulo.");

        Catalog catalog = _catalogRepository.FindByTitle(catalogDto.Title);
        if (catalog == null)
            throw new ArgumentException("El catálogo no existe.");
    
        var items = catalog.Items.AsQueryable();

        if (_sessionManager.IsOperario())
            items = items.Where(i => !i.NonCanon);
        return catalog.Items.Select(i => new ItemDTO
        {
            id = i.Id,
            Title = i.Title,
            Brand = i.Brand,
            Model = i.Model,
            Description = i.Description,
            Category = i.Category,
            NonCanon = i.NonCanon,
            InCluster = i.InCluster,
            Catalog = catalogDto
        }).ToList();
    }


    public ItemDTO GetItemById(CatalogDTO c, int id)
    {
        if (c == null) throw new ArgumentException("El catálogo no puede ser nulo.");
        Catalog catalog = _catalogRepository.FindByTitle(c.Title);
        Item i = catalog.Items.Find(item => item.Id == id);
        ItemDTO itemDto = new ItemDTO
        {
            Title = i.Title,
            Brand = i.Brand,
            Model = i.Model,
            Description = i.Description,
            Category = i.Category,
            Catalog = c,
            NonCanon = i.NonCanon,
            InCluster = i.InCluster,
            id = i.Id
        };
        return itemDto;
    }
    
    public void AddItemOnCatalog(Catalog catalog, Item item, string usuario)
    {
        if (catalog == null)
            throw new ArgumentException("El catálogo no puede ser nulo.");

        if (item == null)
            throw new ArgumentException("El ítem no puede ser nulo.");

        item.Catalog = catalog;
        catalog.AddItem(item);

    
        _auditService.Register(
            usuario,
            "Asociar Ítem",
            $"El ítem '{item.Title}' fue agregado al catálogo '{catalog.Title}'"
        );
    }


}

