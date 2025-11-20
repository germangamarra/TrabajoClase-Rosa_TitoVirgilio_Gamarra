using Domain;
using Repository;
using Repository.Tests.ContextFactory;
using Services.DTOs;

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

    [TestMethod]
    public void CreateNotification_ShouldAddNotification()
    {
        var item = new ItemDTO
        {
            id = 10,
            Title = "Mouse"
        };

        _service.createNotification(new List<ItemDTO> { item }, "user1");

        var notis = _repo.GetAllUnreadNotificationsFromUser("user1");

        Assert.AreEqual(1, notis.Count);
        Assert.AreEqual(10, notis[0].ItemId);
        Assert.AreEqual("Mouse", notis[0].itemTitle);
    }
  
    [TestMethod]
    public void CreateNotification_EmptyList_ShouldDoNothing()
    {
        _service.createNotification(new List<ItemDTO>(), "user1");

        Assert.AreEqual(0, _repo.GetAllUnreadNotificationsFromUser("user1").Count);
    }
  
    [TestMethod]
    public void NotificationAlreadyExists_ShouldReturnTrue()
    {
        var item = new ItemDTO { id = 5, Title = "Monitor" };

        _service.createNotification(new List<ItemDTO> { item }, "user1");

        bool exists = _service.NotificationAlreadyExists("user1", item);

        Assert.IsTrue(exists);
    }
    [TestMethod]
    public void MarkNotificationsAsRead_ShouldMarkAsRead()
    {
        var noti = Notification.CreateLowStock("user1", 7, "CPU");
        _repo.Add(noti);
        
        _service.markNotificationsAsRead(noti.Id);

        var stored = _repo.GetNotificationById(noti.Id);

        Assert.IsTrue(stored.IsRead);
    }
    [TestMethod]
    public void GetAllUnreadNotifications_ShouldReturnOnlyUnread()
    {
        var n1 = Notification.CreateLowStock("user1", 1, "Item1");
        var n2 = Notification.CreateLowStock("user1", 2, "Item2");

        _repo.Add(n1);
        _repo.Add(n2);

        _repo.markAsRead(n1);

        var unread = _service.getAllUnreadNotificationsFromUser("user1");

        Assert.AreEqual(1, unread.Count);
        Assert.AreEqual(2, unread[0].ItemId);
    }


}