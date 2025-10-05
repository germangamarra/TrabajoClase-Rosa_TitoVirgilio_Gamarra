using Domain;
namespace Repository;

public class CatalogRepository
{
    private List<Catalog> _catalogs;

    public CatalogRepository()
    {
        _catalogs = new List<Catalog>();
    }

    public List<Catalog> GetCatalog()
    {
        return _catalogs;
    }

    public void Add(Catalog catalog)
    {
        _catalogs.Add(catalog);
    }

    public Catalog FindByTitle(string title)
    {
        return _catalogs.FirstOrDefault(c => c.Title == title);
    }
   
    public void DeleteCatalog(Catalog catalog)
    {
        _catalogs.Remove(catalog);
    }

 
}



