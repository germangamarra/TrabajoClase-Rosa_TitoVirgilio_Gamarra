using Repository;
using Services;
using Repository.Tests.ContextFactory;

namespace Services.Test;

    [TestClass]
public class ConfigServiceTest
{
    private ConfigRepository _configRepository;
    private ConfigService _configService;
    private SqlContext _context;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextFactory.CreateInMemoryContext();
        _configRepository = new ConfigRepository(_context);
        _configService = new ConfigService(_configRepository);
        
    }
    
    [TestMethod]
    public void GetDefaultPassword_WhenNoConfigExists_ShouldReturnEmptyString()
    {
        var result = _configService.GetDefaultPassword();
        Assert.AreEqual("", result);
    }
    
    [TestMethod]
    public void SetDefaultPassword_ShouldPersistPassword()
    {
        _configService.SetDefaultPassword("Ort2025!");

        var stored = _configService.GetDefaultPassword();

        Assert.AreEqual("Ort2025!", stored);
    }
    
    [TestMethod]
    public void SetDefaultPassword_ShouldUpdateExistingRecord()
    {
        _configService.SetDefaultPassword("Primera");
        _configService.SetDefaultPassword("Segunda");

        var stored = _configService.GetDefaultPassword();

        Assert.AreEqual("Segunda", stored);
    }
}