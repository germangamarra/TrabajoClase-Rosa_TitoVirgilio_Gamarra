using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class CatalogService
{
    private readonly SessionManager _sessionManager;
    private CatalogRepository _catalogRepository;
    private int _internalSequence = 1;

    public CatalogService(CatalogRepository catalogRepository, SessionManager sessionManager)
    {
        _catalogRepository = catalogRepository;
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
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden agregar ítems .");
        
        if (!IsAlphaNumeric(title) || !IsAlphaNumeric(description))
            throw new ArgumentException("El título y la descripción deben ser alfanuméricos.");

        if (price <= 0)
            throw new ArgumentException("El precio debe ser mayor que 0.");

        if (stock < 1)
            throw new ArgumentException("El stock debe ser mayor o igual que 1.");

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
    }

    public string CreateCatalog(string title, string description)
    {
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden crear catalogos .");
        
        if (Exists(title)) return "e1";
        if (!IsAlphaNumeric(title) || !IsAlphaNumeric(description)) return "e2";

        var catalog = new Catalog(title, description);
        _catalogRepository.Add(catalog);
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

    
        Catalog catalog = _catalogRepository.FindByTitle(dto.Catalog.Title)
                          ?? throw new ArgumentException($"No se encontró el catálogo '{dto.Catalog.Title}'.");


        Item item = catalog.Items.FirstOrDefault(i => i.Id == dto.id)
                    ?? throw new ArgumentException($"No se encontró el ítem con ID {dto.id} en el catálogo '{catalog.Title}'.");


        item.Title = dto.Title;
        item.Brand = dto.Brand;
        item.Model = dto.Model;
        item.Description = dto.Description;
        item.Category = dto.Category;
        item.Price = dto.Price;
        item.Stock = dto.Stock;
        item.Image = dto.Image;


        _catalogRepository.Update(catalog);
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

        if (c == null)
            throw new ArgumentException($"El catálogo '{title}' no existe.");

        GetAllItemsFromCatalog(c); 

        var dto = new CatalogDTO
        {
            Title = c.Title,
            Description = c.Description,
            Clusters = GetCatalogClustersByTitle(title)
        };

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


    public bool DeleteItem(ItemDTO itemDto)
    {
        if (_sessionManager.IsOperario())
            throw new UnauthorizedAccessException("Los operarios no pueden eliminar ítems.");

        var catalog = GetCatalogByTitleEntity(itemDto.Catalog.Title);
        var item = catalog.Items.FirstOrDefault(i => i.Id == itemDto.id);
        if (item == null) return false;
        
        bool clusterDeleted = DeleteClusterIfEmpty(catalog, item);

        catalog.Items.Remove(item);

        _catalogRepository.Update(catalog);
        return clusterDeleted;
    }


    public bool DeleteClusterIfEmpty(Catalog catalog, Item item)
    {
        bool clusterDeleted = false;
        var clustersToRemove = new List<Cluster>();

        foreach (var cluster in catalog.Clusters.ToList())
        {
            if (cluster.ClusterItems.Contains(item))
            {
                bool eraCanonico = cluster.CanonicalItem?.Id == item.Id;

                cluster.RemoveItemFromCluster(item);

                int count = cluster.ClusterItems.Count;

                if (count == 0)
                {
                   
                    clustersToRemove.Add(cluster);
                    clusterDeleted = true;
                }
                else if (count == 1)
                {
                   
                    var unico = cluster.ClusterItems[0];
                    unico.InCluster = false;
                    unico.NonCanon = false;

                    clustersToRemove.Add(cluster);
                    clusterDeleted = true;
                }
                else
                {
                    
                    if (eraCanonico)
                    {
                        cluster.CanonicalItem = cluster.ClusterItems
                            .OrderByDescending(i => i.Description?.Length ?? 0)
                            .ThenByDescending(i => i.Title?.Length ?? 0)
                            .ThenBy(i => i.Id)
                            .First();
                    }
                }
            }
        }

        foreach (var rm in clustersToRemove)
        {
            catalog.Clusters.Remove(rm);
        } 
        return clusterDeleted;
    }
    public List<ItemDTO> ObtainCanonicalItemsFromClusters(CatalogDTO catalogDto)
    {
        Catalog? catalog = _catalogRepository.FindByTitle(catalogDto.Title);
        if (catalog == null)
            throw new ArgumentException($"El catálogo '{catalogDto.Title}' no existe.");
        
        if (catalog.Items == null || catalog.Items.Count == 0)
            return new List<ItemDTO>();

        return catalog.Items
            .Where(i => i.InCluster && !i.NonCanon)
            .Select(i =>
            {
                var cluster = _catalogRepository.FindClusterByCanonicalItemTitle(i.Title);
                if (cluster != null)
                    i.Stock = cluster.StockTotal;

                return new ItemDTO(i);
            })
            .ToList();
    }
    
    public List<ItemDTO> GetAllCanonincalItemsFromAllCatalogs()
    {
        List<Catalog> catalogs = _catalogRepository.GetCatalog();
        List<ItemDTO> canonicalItems = new List<ItemDTO>();

        foreach (var catalog in catalogs)
        {
            var items = catalog.Items
                .Where(i => i.InCluster && !i.NonCanon)
                .Select(i =>
                {
                    var cluster = _catalogRepository.FindClusterByCanonicalItemTitle(i.Title);
                    if (cluster != null)
                        i.Stock = cluster.StockTotal;

                    return new ItemDTO(i);
                })
                .ToList();

            canonicalItems.AddRange(items);
        }

        return canonicalItems;
    }

    public List<ItemDTO> ObtainCanonicalItemsFromClustersCreatedByUserWithLessStockThanWanted(string userId)
    {
        List <ItemDTO> allCanonItems = GetAllCanonincalItemsFromAllCatalogs();
        List<ItemDTO> filteredItems = new List<ItemDTO>();
        for (int i = 0; i < allCanonItems.Count; i++)
        {
            Cluster cluster = _catalogRepository.FindClusterByCanonicalItemTitle(allCanonItems[i].Title);
            bool needsNotification = cluster != null && cluster.OwnerUserID == userId && cluster.StockTotal < cluster.UmbralCluster;
            if (needsNotification)
            {
                filteredItems.Add(allCanonItems[i]);
            }
        }
        return filteredItems;
    }
}
