using Domain;
using Repository;

namespace Services;

public class CatalogService{
    
    private CatalogRepository _catalogRepository;
    
    public CatalogService(CatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository;
    }
    
    public void CreateCatalog(string title,string description)
    {
        var catalog = new Catalog(title,description);
        _catalogRepository.Add(catalog);
    }
    
    
}