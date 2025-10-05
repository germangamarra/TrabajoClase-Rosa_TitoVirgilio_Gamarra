using Domain;
using Repository;

namespace Services;

public class CatalogService{
    
    private CatalogRepository _catalogRepository;
    
    public CatalogService(CatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository;
    }
    
   
    
    
}