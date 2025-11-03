using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class CatalogRepository
{
    private SqlContext _context;
    
    public CatalogRepository(SqlContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public CatalogRepository()
    {
        throw new NotImplementedException();
    }

    public List<Catalog> GetCatalog()
    {
        return _context.Catalogs
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.ClusterItems)
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.CanonicalItem)
            .Include(c => c.Items)
            .AsNoTracking() 
            .ToList();
    }

    public void Add(Catalog catalog)
    {
        _context.Catalogs.Add(catalog);
        _context.SaveChanges();
    }

    public Catalog? FindByTitle(string title)
    {
        return _context.Catalogs
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.ClusterItems)
            .Include(c => c.Items)
            .FirstOrDefault(c => c.Title == title);
    }
   
    public void DeleteCatalog(Catalog catalog)
    {
        _context.Catalogs.Remove(catalog);
        _context.SaveChanges();
    }

    public Cluster? FindClusterByCanonicalItemId(int id)
    {
        var catalogs = _context.Catalogs
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.ClusterItems)
            .Include(c => c.Clusters)
            .ThenInclude(cl => cl.CanonicalItem)
            .ToList();

        foreach (var catalog in catalogs)
        {
            foreach (var cluster in catalog.Clusters)
            {
                if (cluster.CanonicalItem != null && cluster.CanonicalItem.Id == id)
                    return cluster;

                if (cluster.ClusterItems.Any(i => i.Id == id))
                    return cluster;
            }
        }
        return null;
    }


}



