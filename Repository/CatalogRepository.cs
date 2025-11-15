using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class CatalogRepository
{
    public readonly SqlContext _context;
    
    public CatalogRepository(SqlContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    public void SaveChanges()
    {
        _context.SaveChanges();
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
        if (catalog == null) throw new ArgumentNullException(nameof(catalog));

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
    
    public Cluster? FindClusterByCanonicalItemTitle(string title)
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
                if (cluster.CanonicalItem != null && cluster.CanonicalItem.Title == title)
                    return cluster;

                if (cluster.ClusterItems.Any(i => i.Title == title))
                    return cluster;
            }
        }
        return null;
    }
    
    public void Update(Catalog catalog)
    {
        _context.Catalogs.Update(catalog);
        _context.SaveChanges();
    }

    public List<Item> GetItemsByCatalogId(int catalogId, bool asNoTracking = false)
    {
        var query = _context.Items.Where(i => i.CatalogId == catalogId);
        if (asNoTracking) query = query.AsNoTracking();
        return query.ToList();
    }
    
}



