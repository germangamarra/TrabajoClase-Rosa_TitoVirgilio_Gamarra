namespace Domain.Tests;

using Domain;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CreateUser_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        string nombre = "Juan";
        string apellido = "Pérez";
        string email = "juanperez@mail.com";
        var fecha = new DateTime(2000,12,31); // MM-DD-YYYY Esto falta comprobarlo aun
        string contrasenia = "1234";

        // Act
        Usuario usuario = new Usuario(nombre, apellido, email, fecha, contrasenia);

        // Assert
        Assert.AreEqual(nombre, usuario.Nombre);
        Assert.AreEqual(apellido, usuario.Apellido);
        Assert.AreEqual(email, usuario.Email);
        Assert.AreEqual(new DateTime(2000, 12, 31), usuario.FechaNacimiento);
        Assert.AreEqual(contrasenia, usuario.Contrasenia);
    }
    
}