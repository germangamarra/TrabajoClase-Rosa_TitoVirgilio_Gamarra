using Repository;
using Repository.Tests.ContextFactory;

namespace Services.Test;
using Services;
using Domain;
using Services.DTOs;


[TestClass]
public class SessionManagerTests
{
    private SqlContext _context = null!;
    private UserRepository _repo = null!;
    private UserService _service = null!;
    private static UserDTO MakeUser(
        string name = "Juan",
        string surname = "Pérez",
        string email = "juan.perez@mail.com",
        Role role = Role.Revisor)
    {
        return new UserDTO
        {
            Name = name,
            Surname = surname,
            Email = email,
            Role = role
        };
    }
   
    [TestInitialize]
    public void Setup()
    {
        _context = SqlContextFactory.CreateInMemoryContext();
        _repo = new UserRepository(_context);
        _service = new UserService(_repo);
    }


    [TestMethod]
    public void NewSessionManager_ShouldStartLoggedOut()
    {
   
        var sm = new SessionManager();

        Assert.IsFalse(sm.IsLoggedIn());
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual("Desconocido", sm.GetCurrentUserName());
        Assert.AreEqual("anonimo@mail.com", sm.GetCurrentUserEmail());
        Assert.IsNull(sm.GetCurrentUser());
    }
    [TestMethod]
    public void Login_WithAdminUser_ShouldSetIsAdminTrue()
    {
        
        var sm = new SessionManager();
        var admin = MakeUser(role: Role.Admin);
        
        sm.Login(admin);
        
        Assert.IsTrue(sm.IsAdmin());
       
        Assert.AreEqual("Admin", sm.GetRoleName());
    }
    [TestMethod]
    public void Login_WithRegularUser_ShouldSetIsAdminFalse()
    {
 
        var sm = new SessionManager();
        var user = MakeUser(role: Role.Revisor);

 
        sm.Login(user);

       
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual("Admin", sm.GetRoleName());
    }
    [TestMethod]
    public void Logout_ShouldClearSessionAndReturnDefaults()
    {
       
        var sm = new SessionManager();
        sm.Login(MakeUser());

       
        sm.Logout();

      
        Assert.IsFalse(sm.IsLoggedIn());
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual("Desconocido", sm.GetCurrentUserName());
        Assert.AreEqual("anonimo@mail.com", sm.GetCurrentUserEmail());
        Assert.IsNull(sm.GetCurrentUser());
    }
    [TestMethod]
    public void Login_NullUser_ShouldThrowArgumentNullException_AndKeepState()
    {
       
        var sm = new SessionManager();

        
        Assert.ThrowsException<ArgumentNullException>(() => sm.Login(null!));

        
        Assert.IsFalse(sm.IsLoggedIn());
        Assert.IsFalse(sm.IsAdmin());
        Assert.IsNull(sm.GetCurrentUser());
    }
    [TestMethod]
    public void GetCurrentUserName_ShouldConcatenateNombreYApellido()
    {
        
        var sm = new SessionManager();
        var user = MakeUser(name: "Ana", surname: "García", email: "ana@mail.com", role: Role.Revisor);

        
        sm.Login(user);
        var name = sm.GetCurrentUserName();

        Assert.AreEqual("Ana García", name);
    }
    
    [TestMethod]
    public void GetCurrentUserEmail_WhenLoggedIn_ShouldReturnEmail()
    {
        // Arrange
        var sm = new SessionManager();
        var user = MakeUser(email: "custom@mail.com");

        // Act
        sm.Login(user);

        // Assert
        Assert.AreEqual("custom@mail.com", sm.GetCurrentUserEmail());
    }
    
    [TestMethod]
    public void IsOperario_WhenUserIsOperario_ShouldReturnTrue()
    {
        var sm = new SessionManager();
        var user = MakeUser(role: Role.Operario);

        sm.Login(user);

        Assert.IsTrue(sm.IsOperario());
        Assert.IsFalse(sm.IsAdmin());
        Assert.IsFalse(sm.IsRevisor());
    }
    [TestMethod]
    public void IsOperario_WhenUserIsNotOperario_ShouldReturnFalse()
    {
        var sm = new SessionManager();
        var user = MakeUser(role: Role.Revisor);

        sm.Login(user);

        Assert.IsFalse(sm.IsOperario());
    }
    [TestMethod]
    public void IsRevisor_WhenUserIsRevisor_ShouldReturnTrue()
    {
        var sm = new SessionManager();
        var user = MakeUser(role: Role.Revisor);

        sm.Login(user);

        Assert.IsTrue(sm.IsRevisor());
    }
    
    [TestMethod]
    public void GetCurrentUser_WhenLoggedIn_ShouldReturnUser()
    {
        var sm = new SessionManager();
        var user = MakeUser();

        sm.Login(user);

        Assert.AreEqual(user, sm.GetCurrentUser());
    }

    [TestMethod]
    public void SetLowStockNotificationFlag_ShouldSetFlagCorrectly()
    {
        var sm = new SessionManager();

        sm.SetLowStockNotificationFlag(true);
        Assert.IsTrue(sm.LowStockNotificationsInitialized);

        sm.SetLowStockNotificationFlag(false);
        Assert.IsFalse(sm.LowStockNotificationsInitialized);
    }


}

       
