namespace Domain.Tests;

using Domain;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CreateUser_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        string Name = "Juan";
        string Surname = "Pérez";
        string email = "juanperez@mail.com";
        var Date = new DateTime(2000,12,31); // MM-DD-YYYY Esto falta comprobarlo aun
        string Password = "1234";

        // Act
        Usuario usuario = new Usuario(Name, Surname, email, Date, Password);

        // Assert
        Assert.AreEqual(Name, usuario.Nombre);
        Assert.AreEqual(Surname, usuario.Apellido);
        Assert.AreEqual(email, usuario.Email);
        Assert.AreEqual(new DateTime(2000, 12, 31), usuario.FechaNacimiento);
        Assert.AreEqual(Password, usuario.Contrasenia);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptyName_ShouldThrowArgumentException()
    {   
    
        string Name = "";
        string Surname = "Pérez";
        string email = "juanperez@mail.com";
        var Date = new DateTime(2000,12,31); 
        string Password = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        Assert.AreEqual("Name can not be empty", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptySurname_ShouldThrowArgumentException()
    {   
    
        string Name = "Juan";
        string Surname = "";
        string email = "juanperez@mail.com";
        var Date = new DateTime(); 
        string Password = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        Assert.AreEqual("Surname can not be empty", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptyMail_ShouldThrowArgumentException()
    {   
    
        string Name = "Juan";
        string Surname = "Perez";
        string email = "";
        var Date = new DateTime(2000,12,31); 
        string Password = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        Assert.AreEqual("Email can not be empty", ex.Message);
    }
    
    
    [TestMethod]
    public void CreateUser_WhenEmptyDate_ShouldThrowArgumentException()
    {   
    
        string Name = "Juan";
        string Surname = "Perez";
        string email = "juanperez@mail.com";
        var Date = DateTime.MinValue; 
        string Password = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        Assert.AreEqual("Date can not be empty", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_DateIsInTheFuture_ShouldThrowArgumentException()
    {   
    
        string Name = "Juan";
        string Surname = "Perez";
        string email = "juanperez@mail.com";
        var Date = DateTime.Now.AddMonths(2); 
        string Password = "1234";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        Assert.AreEqual("Date can not be in the future", ex.Message);
    }
    
    [TestMethod]
    public void CreateUser_WhenEmptyPassWord_ShouldThrowArgumentException()
    {   
    
        string Name = "Juan";
        string Surname = "Perez";
        string email = "juanperez@mail.com";
        var Date = new DateTime(2000,12,31); 
        string Password = "";
        
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, email, Date, Password);
        });
        
        
    }
    
    [DataTestMethod]
    [DataRow("")]                       
    [DataRow("   ")]                    
    [DataRow(null)]                     
    [DataRow("sin-arroba.com")]         
    [DataRow("user@")]                  
    [DataRow("@domain.com")]           
    [DataRow("user@domain")]           
    [DataRow("user@.com")]              
    [DataRow("user@domain..com")]       
    [DataRow("user domain@com")]        
    [DataRow("user@domain,com")]        
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException(string badEmail)
    {
        string Name = "Juan";
        string Surname = "Perez";
        var Date = new DateTime(2000,12,31); 
        string Password = "";
       
        Func<Usuario> build = () => new Usuario(Name, Surname, badEmail, Date, Password);

     
        var ex = Assert.ThrowsException<ArgumentException>(() => {
            var user = new Usuario(Name, Surname, badEmail, Date, Password);
        });

   
        Assert.AreEqual("Email must look like - name@mail.com -", ex.Message);
    }

}