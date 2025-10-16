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
}

       
