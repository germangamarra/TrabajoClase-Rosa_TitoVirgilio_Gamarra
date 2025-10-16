namespace Services.Test;
using Services;
using Services.DTOs;


[TestClass]
public class SessionManagerTests
{
    private static UserDTO MakeUser(
        string nombre = "Juan",
        string apellido = "Pérez",
        string email = "juan.perez@mail.com",
        bool role = false)
    {
        return new UserDTO
        {
            Nombre = nombre,
            Apellido = apellido,
            Email = email,
            Role = role
        };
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
        var admin = MakeUser(role: true);

        /
        sm.Login(admin);

        /
        Assert.IsTrue(sm.IsAdmin());
       
        Assert.AreEqual(sm.IsAdmin(), sm.GetRole());
    }
    [TestMethod]
    public void Login_WithRegularUser_ShouldSetIsAdminFalse()
    {
 
        var sm = new SessionManager();
        var user = MakeUser(role: false);

 
        sm.Login(user);

       
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual(sm.IsAdmin(), sm.GetRole());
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
        var user = MakeUser(nombre: "Ana", apellido: "García", email: "ana@mail.com", role: false);

        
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

}

       
