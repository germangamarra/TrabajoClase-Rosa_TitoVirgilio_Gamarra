using Repository;
using Repository.Tests.ContextFactory;

namespace Services.Test;

[TestClass]
public class NotificationServiceTests
{
    private SqlContext _context = null!;
    private NotificatoionRepository _repo = null!;
    private NotificationService _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextFactory.CreateInMemoryContext();
        _repo = new NotificatoionRepository(_context);
        _service = new NotificationService(_repo);
    }
   
    [TestMethod]
    public void GetAllUnreadNotifications_NoNotifications_ShouldReturnEmpty()
    {
        var result = _service.getAllUnreadNotificationsFromUser("user1");
        Assert.AreEqual(0, result.Count);
    }


}