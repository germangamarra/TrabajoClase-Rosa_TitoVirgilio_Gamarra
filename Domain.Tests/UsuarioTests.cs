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
    
    [TestMethod]
    public void CreateUser_WhenEmptyName_ShouldThrowArgumentException()
    {   
    
        string nombre = "";
        string apellido = "Pérez";
        string email = "juanperez@mail.com";
        var fecha = new DateTime(2000,12,31); 
        string contrasenia = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("El Nombre no puede estar vacío.", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptySurname_ShouldThrowArgumentException()
    {   
    
        string nombre = "Juan";
        string apellido = "";
        string email = "juanperez@mail.com";
        var fecha = new DateTime(); 
        string contrasenia = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("El Apellido no puede estar vacío.", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptyMail_ShouldThrowArgumentException()
    {   
    
        string nombre = "Juan";
        string apellido = "Perez";
        string email = "";
        var fecha = new DateTime(2000,12,31); 
        string contrasenia = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("El Email no puede estar vacío.", ex.Message);
    }
    
    
    [TestMethod]
    public void CreateUser_WhenEmptyDate_ShouldThrowArgumentException()
    {   
    
        string nombre = "Juan";
        string apellido = "Perez";
        string email = "juanperez@mail.com";
        var fecha = DateTime.MinValue; 
        string contrasenia = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("La Fecha no puede estar vacía.", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_DateIsInTheFuture_ShouldThrowArgumentException()
    {   
    
        string nombre = "Juan";
        string apellido = "Perez";
        string email = "juanperez@mail.com";
        var fecha = DateTime.Now.AddMonths(2); 
        string contrasenia = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("La fecha no puede ser en el futuro.", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptyPassWord_ShouldThrowArgumentException()
    {   
    
        string nombre = "Juan";
        string apellido = "Perez";
        string email = "juanperez@mail.com";
        var fecha = new DateTime(2000,12,31); 
        string contrasenia = "";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(nombre, apellido, email, fecha, contrasenia);
        });
        
        Assert.AreEqual("La contraseña no puede estar vacía.", ex.Message);
    }

}