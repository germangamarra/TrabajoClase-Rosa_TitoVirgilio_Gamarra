using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class CatalogService
{
    private readonly AuditService _auditService;
    private readonly SessionManager _sessionManager;
    private CatalogRepository _catalogRepository;
    private int _internalSequence = 1;

    public CatalogService(CatalogRepository catalogRepository, AuditService auditService, SessionManager sessionManager)
    {
        _catalogRepository = catalogRepository;
        _auditService = auditService;
        _sessionManager = sessionManager;
    }

    public void AddItemToCatalog(
        string title,
        string brand,
        string model,
        string description,
        string category,
        string catalog,
        double price,
        int stock,
        string? imageBase64
    )
    {
        if (!IsAlphaNumeric(title) || !IsAlphaNumeric(description))
            throw new ArgumentException("El título y la descripción deben ser alfanuméricos.");

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor que 0.");

        if (stock < 0)
            throw new ArgumentException("El stock debe ser mayor o igual que 0.");

        if (!IsNullOrBase64(imageBase64))
            throw new ArgumentException("La imagen debe estar en formato Base64.");

        Catalog c = _catalogRepository.FindByTitle(catalog);
        if (c == null)
            throw new ArgumentException($"No se encontró el catálogo '{catalog}'.");

        var item = new Item
        {
            Title = title,
            Brand = brand,
            Model = model,
            Description = description,
            Category = category,
            Catalog = c,
            NonCanon = false,
            InCluster = false,
            Price = price,
            Stock = stock,
            Image = imageBase64
        };

        c.AddItem(item);
        _catalogRepository.Update(c);

        _auditService.Register(
            _sessionManager.GetCurrentUserEmail(),
            "Alta de ítem",
            $"Se agregó el ítem '{title}' al catálogo '{catalog}'."
        );
    }

   

    public string CreateCatalog(string title, string description)
    {
        var normalizedTitle = title.Trim();
        var normalizedDescription = string.IsNullOrWhiteSpace(description) ? string.Empty : description.Trim();
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden crear catálogos.");
        
        
        if (Exists(title)) return "e1";
        if (!IsAlphaNumeric(title) || !IsAlphaNumeric(description)) return "e2";

        if (Exists(normalizedTitle)) return "e1";
        if (!IsAlphaNumeric(normalizedTitle) || 
            (!string.IsNullOrEmpty(normalizedDescription) && !IsAlphaNumeric(normalizedDescription)))
            return "e2";

        var catalog = new Catalog(normalizedTitle, normalizedDescription);
        _catalogRepository.Add(catalog);

        _catalogRepository.SaveChanges();

        return "correcto";
    }


    private bool IsAlphaNumeric(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return false;
        return Regex.IsMatch(input, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑ ]+$");
    }

    private bool IsNullOrBase64(string? s)
    {
        if (string.IsNullOrEmpty(s)) return true;
        try
        {
            Convert.FromBase64String(s);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<CatalogDTO> GetAllCatalogs()
    {
        List<Catalog> list = _catalogRepository.GetCatalog();
        List<CatalogDTO> catalogDtos = new List<CatalogDTO>();

        foreach (var c in list)
        {
            foreach (var _ in GetAllItemsFromCatalog(c)) { }

            CatalogDTO dto = new CatalogDTO
            {
                Title = c.Title,
                Description = c.Description
            };
            catalogDtos.Add(dto);
        }

        return catalogDtos;
    }
    
    public void UpdateItem(ItemDTO dto)
    {
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden editar ítems .");
        
        if (dto == null)
            throw new ArgumentNullException(nameof(dto), "El ítem no puede ser nulo.");
        if (dto.Catalog == null)
            throw new ArgumentNullException(nameof(dto.Catalog), "El catálogo del ítem no puede ser nulo.");

        // Buscar el catálogo real
        Catalog catalog = _catalogRepository.FindByTitle(dto.Catalog.Title)
                          ?? throw new ArgumentException($"No se encontró el catálogo '{dto.Catalog.Title}'.");

        // Buscar el ítem dentro del catálogo
        Item item = catalog.Items.FirstOrDefault(i => i.Id == dto.id)
                    ?? throw new ArgumentException($"No se encontró el ítem con ID {dto.id} en el catálogo '{catalog.Title}'.");

        // Actualizar campos básicos
        item.Title = dto.Title;
        item.Brand = dto.Brand;
        item.Model = dto.Model;
        item.Description = dto.Description;
        item.Category = dto.Category;
        item.Price = dto.Price;
        item.Stock = dto.Stock;
        item.Image = dto.Image;

        // Persistir cambios
        _catalogRepository.Update(catalog);

        // Registrar auditoría si la tenés disponible
        _auditService?.Register(
            "Sistema",
            "Actualización de ítem",
            $"Ítem '{item.Title}' actualizado en catálogo '{catalog.Title}'."
        );
    }


    public void AddCatalog(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título no puede estar vacío.", nameof(title));

        Catalog c = new Catalog(title, description);
        _catalogRepository.Add(c);
    }

    public void DeleteCatalog(string title)
    {
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden eliminar catálogos.");
        
        var catalog = _catalogRepository.FindByTitle(title);
        if (catalog != null)
        {
            _catalogRepository.DeleteCatalog(catalog);
        }
    }

    public CatalogDTO GetCatalogByTitle(string title)
    {
        Catalog c = _catalogRepository.FindByTitle(title);
        CatalogDTO dto = new CatalogDTO
        {
            Title = c.Title,
            Description = c.Description
        };
        GetAllItemsFromCatalog(c);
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
        if (catalog == null) return new List<ClusterDTO>();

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
                    Image = cluster.CanonicalItem?.Image,
                    Price = cluster.CanonicalItem?.Price ?? 0,
                    Stock = cluster.CanonicalItem?.Stock ?? 0,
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
                    Image = i.Image,
                    Price = i.Price,
                    Stock = i.Stock,
                    Catalog = new CatalogDTO
                    {
                        Title = catalog.Title,
                        Description = catalog.Description
                    }
                }).ToList()
            };

            clusterDtos.Add(clusterDto);
        }

        return clusterDtos;
    }

    public List<ItemDTO> GetAllItemsFromCatalog(CatalogDTO catalogo)
    {
        Catalog c = _catalogRepository.FindByTitle(catalogo.Title);
        List<ItemDTO> itemsDTO = c.Items.Select(i => new ItemDTO(i)).ToList();
        return itemsDTO;
    }

    public List<ItemDTO> GetAllItemsFromCatalog(Catalog catalogo)
    {
        List<Item> items = catalogo.Items;
        List<ItemDTO> itemsDto = new List<ItemDTO>();

        foreach (var item in items)
        {
            ItemDTO itemDto = new ItemDTO
            {
                id = item.Id,
                Title = item.Title,
                Brand = item.Brand,
                Model = item.Model,
                Description = item.Description,
                Category = item.Category,
                Image = item.Image,
                Price = item.Price,
                Stock = item.Stock,
                Catalog = new CatalogDTO
                {
                    Title = catalogo.Title,
                    Description = catalogo.Description
                },
                InCluster = item.InCluster,
                NonCanon = item.NonCanon
            };
            itemsDto.Add(itemDto);
        }

        return itemsDto;
    }

    public int GetNextItemId(List<int>? takenIds = null)
    {
        var allExistingIds = _catalogRepository.GetCatalog()
            .SelectMany(c => c.Items)
            .Select(i => i.Id)
            .ToList();

        var allIds = (takenIds ?? new List<int>()).Concat(allExistingIds).ToList();

        int maxId = allIds.Any() ? allIds.Max() : _internalSequence;
        int next = maxId + 1;

        _internalSequence = next + 1;
        return next;
    }

    
    public void DeleteItem(ItemDTO itemDto)
    {
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden eliminar ítems.");
        var catalog = GetCatalogByTitleEntity(itemDto.Catalog.Title);
        var item = catalog.Items.FirstOrDefault(i => i.Id == itemDto.id);
        if (item == null) return;

        // Eliminar el ítem del catálogo
        catalog.Items.Remove(item);

        // Usar una copia para iterar y evitar modificar la colección mientras se recorre
        var clustersToRemove = new List<Cluster>();
        foreach (var cluster in catalog.Clusters.ToList())
        {
            if (cluster.ClusterItems.Contains(item))
            {
                cluster.RemoveItemFromCluster(item);

                if (cluster.ClusterItems.Count <= 1)
                {
                    if (cluster.CanonicalItem != null)
                    {
                        cluster.CanonicalItem.InCluster = false;
                        cluster.CanonicalItem.NonCanon = false;
                    }

                    clustersToRemove.Add(cluster);

                    _auditService.Register(
                        _sessionManager.GetCurrentUserEmail(),
                        "Cluster eliminado",
                        $"Cluster eliminado automáticamente del catálogo '{catalog.Title}' al quedar con {cluster.ClusterItems.Count} ítem(s). Canonical: '{cluster.CanonicalItem?.Title ?? "N/A"}'"
                    );
                }
            }
        }

        // Eliminar los clusters recolectados fuera del foreach
        foreach (var rm in clustersToRemove)
        {
            catalog.Clusters.Remove(rm);
        }

        // Auditoría de eliminación de ítem (una vez)
        _auditService.Register(
            _sessionManager.GetCurrentUserEmail(),
            "Eliminación de ítem",
            $"Se eliminó el ítem '{item.Title}' del catálogo '{catalog.Title}'."
        );

        // Persistir cambios en el repositorio si aplica
        _catalogRepository.Update(catalog);
    }
    
}
