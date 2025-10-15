using Domain;

namespace Services;

public class ItemService
{
    
    
    
    
    private readonly DetecDuplicateService _duplicateService;
    private readonly AuditService _auditService;
    private readonly SessionManager _session;
    
    
    
    public ItemService(DetecDuplicateService duplicateService, AuditService auditService, SessionManager session)
    {
        _duplicateService = duplicateService;
        _auditService = auditService;
        _session = session;
    }
    public void CreateItem(string title, string brand, string model, string description, string category, Catalog catalog)
    {
        var usuario = _session.GetCurrentUserName();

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

        catalog.AddItem(item);

        _auditService.Registrar(usuario, "Alta de Ítem", $"Se creó el ítem '{item.Title}' en catálogo '{catalog.Title}'");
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

