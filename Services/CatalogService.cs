using Domain;
using Repository;

namespace Services;

public class CatalogService
{
    private readonly CatalogRepository _catalogRepository;
    private readonly ClusterService _clusterService;
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;
    private int _internalSequence = 1;

    public CatalogService(
        CatalogRepository catalogRepository,
        ClusterService clusterService,
        AuditService auditService,
        SessionManager sessionManager)
    {
        _catalogRepository = catalogRepository ?? throw new ArgumentNullException(nameof(catalogRepository));
        _clusterService = clusterService ?? throw new ArgumentNullException(nameof(clusterService));
        _auditService = auditService ?? throw new ArgumentNullException(nameof(auditService));
        _sessionManager = sessionManager ?? throw new ArgumentNullException(nameof(sessionManager));
    }


    public bool CreateCatalog(string title, string description)
    {
        if (Exists(title))
            return false;

        var catalog = new Catalog(title, description);
        _catalogRepository.Add(catalog);

        _auditService.Registrar("system", "Crear catálogo", $"Catálogo '{title}' creado correctamente.");
        return true;
    }

    public List<Catalog> GetAllCatalogs()
    {
        return _catalogRepository.GetCatalog();
    }

    public void AddCatalog(Catalog catalog)
    {
        _catalogRepository.Add(catalog);
        _auditService.Registrar("system", "Agregar catálogo", $"Se agregó el catálogo '{catalog.Title}'.");
    }

    public void DeleteCatalog(string title)
    {
        var catalog = _catalogRepository.FindByTitle(title);
        if (catalog != null)
        {
            _catalogRepository.DeleteCatalog(catalog);
            _auditService.Registrar("system", "Eliminar catálogo", $"Catálogo '{title}' eliminado correctamente.");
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
        var existing = _catalogRepository
            .GetCatalog()
            .SelectMany(c => c.Items)
            .FirstOrDefault(i => i.Id == item.Id);

        if (existing != null)
        {
            existing.Title = item.Title;
            existing.Model = item.Model;
            existing.Brand = item.Brand;
            existing.Category = item.Category;
            existing.Description = item.Description;

            string currentUser = _sessionManager.GetCurrentUserName();
            _auditService.Registrar(
                currentUser,
                "Editar ítem",
                $"Ítem '{item.Title}' (Id:{item.Id}) actualizado correctamente en su catálogo '{item.Catalog?.Title ?? "N/A"}'."
            );
        }
    }

    public void DeleteItem(Item item)
    {
        if (item == null) return;

        var catalog = _catalogRepository
            .GetCatalog()
            .FirstOrDefault(c => c.Items.Contains(item));

        if (catalog != null)
        {
            catalog.Items.Remove(item);

            string currentUser = _sessionManager.GetCurrentUserName();
            _auditService.Registrar(
                currentUser,
                "Eliminar ítem",
                $"Ítem '{item.Title}' (Id:{item.Id}) eliminado del catálogo '{catalog.Title}'."
            );
        }

        // Eliminar también del cluster si pertenece a uno
        _clusterService.RemoveItemFromCluster(item);
    }
}
