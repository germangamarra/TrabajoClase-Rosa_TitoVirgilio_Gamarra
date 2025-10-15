using Domain;
using Repository;
using Repository;
using Services.DTOs;
namespace Services;

public class ItemService
{
    
    private readonly CatalogRepository _catalogRepository;
    private readonly DetecDuplicateService _duplicateService;
    private readonly AuditService _auditService;
    private readonly SessionManager _session;
    
    
    
    public ItemService(DetecDuplicateService duplicateService, AuditService auditService, SessionManager session, CatalogRepository catalogRepository)
    {
        _duplicateService = duplicateService;
        _auditService = auditService;
        _session = session;
        _catalogRepository = catalogRepository;
    }
    public void CreateItem(string title, string brand, string model, string description, string category, Catalog catalog)
    {
       
    }
    
    public List<ItemDTO> GetAllItems(CatalogDTO catalogDto)
    {
        if (catalogDto == null)
            throw new ArgumentException("El catálogo no puede ser nulo.");

        Catalog catalog = _catalogRepository.FindByTitle(catalogDto.Title);
        if (catalog == null)
            throw new ArgumentException("El catálogo no existe.");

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

        // 🔹 Registrar log
        _auditService.Registrar(
            usuario,
            "Asociar Ítem",
            $"El ítem '{item.Title}' fue agregado al catálogo '{catalog.Title}'"
        );
    }


}

