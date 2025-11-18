namespace Repository;
using Domain;

public class AuditoryRepository
{
    private readonly SqlContext _context;

    public AuditoryRepository(SqlContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    
    public void addAuditory(Auditory auditory)
    {
        _context.Auditories.Add(auditory);
        _context.SaveChanges();
    }
    
    public List<Auditory> GetAuditories()
    {
        return _context.Auditories.ToList();
    }
}