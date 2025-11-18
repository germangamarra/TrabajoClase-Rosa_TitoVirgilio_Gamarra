using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Repository.Tests;

[TestClass]
public class AuditoryRepositoryTests
{
    private SqlContext _context = null!;
    private AuditoryRepository _repo = null!;

    [TestInitialize]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<SqlContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SqlContext(options);
        _repo = new AuditoryRepository(_context);
    }
    
    
    [TestMethod]
    public void AddAuditory_ShouldPersistEntry()
    {
        var entry = new Auditory
        {
            User = "TestUser",
            Action = "TestAction",
            Detail = "TestDetail",
            Timestamp = DateTime.UtcNow
        };

        _repo.addAuditory(entry);

        var stored = _context.Auditories.ToList();

        Assert.AreEqual(1, stored.Count);
        Assert.AreEqual("TestUser", stored[0].User);
        Assert.AreEqual("TestAction", stored[0].Action);
        Assert.AreEqual("TestDetail", stored[0].Detail);
    }
    
    [TestMethod]
    public void GetAuditories_InitiallyEmpty_ShouldReturnEmpty()
    {
        var result = _repo.GetAuditories();

        Assert.IsNotNull(result);
        Assert.AreEqual(0, result.Count);
    }
    [TestMethod]
    public void GetAuditories_ShouldReturnAllEntries()
    {
        var a1 = new Auditory { User = "U1", Action = "A1", Detail = "D1", Timestamp = DateTime.UtcNow };
        var a2 = new Auditory { User = "U2", Action = "A2", Detail = "D2", Timestamp = DateTime.UtcNow.AddMinutes(1) };

        _repo.addAuditory(a1);
        _repo.addAuditory(a2);

        var result = _repo.GetAuditories();

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("U1", result[0].User);
        Assert.AreEqual("U2", result[1].User);
    }

    [TestMethod]
    public void AddAuditory_ShouldIncreaseContextCount()
    {
        Assert.AreEqual(0, _context.Auditories.Count());

        _repo.addAuditory(new Auditory
        {
            User = "Tester",
            Action = "Act",
            Detail = "Det",
            Timestamp = DateTime.UtcNow
        });

        Assert.AreEqual(1, _context.Auditories.Count());
    }
}
