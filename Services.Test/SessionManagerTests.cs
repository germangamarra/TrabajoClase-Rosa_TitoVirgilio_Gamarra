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
        // Arrange
        var sm = new SessionManager();

        // Act & Assert
        Assert.IsFalse(sm.IsLoggedIn());
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual("Desconocido", sm.GetCurrentUserName());
        Assert.AreEqual("anonimo@mail.com", sm.GetCurrentUserEmail());
        Assert.IsNull(sm.GetCurrentUser());
    }
    [TestMethod]
    public void Login_WithAdminUser_ShouldSetIsAdminTrue()
    {
        // Arrange
        var sm = new SessionManager();
        var admin = MakeUser(role: true);

        // Act
        sm.Login(admin);

        // Assert
        Assert.IsTrue(sm.IsAdmin());
        // GetRole es un alias de IsAdmin: deben dar lo mismo
        Assert.AreEqual(sm.IsAdmin(), sm.GetRole());
    }
    [TestMethod]
    public void Login_WithRegularUser_ShouldSetIsAdminFalse()
    {
        // Arrange
        var sm = new SessionManager();
        var user = MakeUser(role: false);

        // Act
        sm.Login(user);

        // Assert
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual(sm.IsAdmin(), sm.GetRole());
    }
    [TestMethod]
    public void Logout_ShouldClearSessionAndReturnDefaults()
    {
        // Arrange
        var sm = new SessionManager();
        sm.Login(MakeUser());

        // Act
        sm.Logout();

        // Assert
        Assert.IsFalse(sm.IsLoggedIn());
        Assert.IsFalse(sm.IsAdmin());
        Assert.AreEqual("Desconocido", sm.GetCurrentUserName());
        Assert.AreEqual("anonimo@mail.com", sm.GetCurrentUserEmail());
        Assert.IsNull(sm.GetCurrentUser());
    }
}

       
