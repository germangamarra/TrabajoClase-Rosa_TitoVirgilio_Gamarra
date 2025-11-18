namespace Repository;
using Domain;

public class AuditoryRepository
{
    private readonly SqlContext _context;

    public AuditoryRepository(SqlContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    
    public void addAuditory(Audit audit)
    {
        _context.Auditories.Add(audit);
        _context.SaveChanges();
    }
    
    public List<Audit> GetAuditories()
    {
        return _context.Auditories.ToList();
    }
}