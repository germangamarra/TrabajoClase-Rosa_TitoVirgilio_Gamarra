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
        var Date = new DateTime(2000, 12, 31);
        string Password = "Ort2025!";
        Role Role = Role.Editor;

        // Act
        User usuario = new User(Name, Surname, email, Date, Password, Role);

        // Assert
        Assert.AreEqual(Name, usuario.Nombre);
        Assert.AreEqual(Surname, usuario.Apellido);
        Assert.AreEqual(email, usuario.Email);
        Assert.AreEqual(new DateTime(2000, 12, 31), usuario.FechaNacimiento);
        Assert.AreEqual(Password, usuario.Contrasenia);
        Assert.AreEqual(Role, usuario.Role);
    }

    [TestMethod]
    public void CreateUser_WhenEmptyName_ShouldThrowArgumentException()
    {
        string Name = "";
        string Surname = "Pérez";
        string email = "juanperez@mail.com";
        var Date = new DateTime(2000, 12, 31);
        string Password = "Ort2025!";
        Role Role = Role.Admin;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, email, Date, Password, Role);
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
        string Password = "Ort2025!";
        Role Role = Role.Admin;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, email, Date, Password, Role);
        });

        Assert.AreEqual("Surname can not be empty", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmptyMail_ShouldThrowArgumentException()
    {
        string Name = "Juan";
        string Surname = "Perez";
        string email = "";
        var Date = new DateTime(2000, 12, 31);
        string Password = "1234";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, email, Date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmptyDate_ShouldThrowArgumentException()
    {
        string Name = "Juan";
        string Surname = "Perez";
        string email = "juanperez@mail.com";
        var Date = DateTime.MinValue;
        string Password = "Ort2025!";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, email, Date, Password, Role);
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
        string Password = "Ort2025!";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, email, Date, Password, Role);
        });

        Assert.AreEqual("Date can not be in the future", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenEmptyPassWord_ShouldThrowArgumentException()
    {
        string name = "Juan";
        string surname = "Perez";
        string email = "juanperez@mail.com";
        var date = new DateTime(2000, 12, 31);
        string password = "";
        Role role = Role.Admin;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(name, surname, email, date, password, role);
        });

        Assert.AreEqual("Password should have one uppercase letter, one lowercase letter, one number, one special character, and be at least 8 characters long", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException()
    {
        string Name = "Juan";
        string Surname = "Perez";
        var Date = new DateTime(2000, 12, 31);
        string Password = "1234";
        string Email = "sin-arroba.com";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, Email, Date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException1()
    {
        string Name = "Juan";
        string Surname = "Perez";
        var Date = new DateTime(2000, 12, 31);
        string Password = "1234";
        string Email = "user@";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, Email, Date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException2()
    {
        string name = "Juan";
        string surname = "Perez";
        var date = new DateTime(2000, 12, 31);
        string Password = "1234";
        string Email = "@domain.com";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(name, surname, Email, date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException3()
    {
        string Name = "Juan";
        string Surname = "Perez";
        var Date = new DateTime(2000, 12, 31);
        string Password = "1234";
        string Email = "user@.com";
        Role Role = Role.Admin;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, Email, Date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WithInvalidEmail_ShouldThrowArgumentException4()
    {
        string Name = "Juan";
        string Surname = "Perez";
        var Date = new DateTime(2000, 12, 31);
        string Password = "1234";
        string Email = "user domain@com";
        Role Role = Role.Editor;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, Email, Date, Password, Role);
        });

        Assert.AreEqual("Email must look like: name@mail.com", ex.Message);
    }

    [TestMethod]
    public void CreateUser_WhenPasswordInvalid_ShouldThrowArgumentException()
    {
        string Name = "Juan";
        string Surname = "Perez";
        string Email = "juanperez@mail.com";
        DateTime Date = new DateTime(2000, 1, 1);
        string Password = "1234";
        Role Role = Role.Admin;

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            var user = new User(Name, Surname, Email, Date, Password, Role);
        });

        Assert.AreEqual("Password should have one uppercase letter, one lowercase letter, one number, one special character, and be at least 8 characters long", ex.Message);
    }
    
[TestMethod]
    public void Equals_MismoEmail_True()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.IsTrue(u1.Equals(u2));
    }
    
    [TestMethod]
    public void Equals_DistintoEmail_False()
    {
        var u1 = new User("A", "B", "test1@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test2@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.IsFalse(u1.Equals(u2));
    }
    
    [TestMethod]
    public void Equals_Null_False()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        Assert.IsFalse(u1.Equals(null));
    }
    
    [TestMethod]
    public void Equals_OtroTipo_False()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        Assert.IsFalse(u1.Equals("string"));
    }
    
    [TestMethod]
    public void GetHashCode_MismoEmail_Igual()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.AreEqual(u1.GetHashCode(), u2.GetHashCode());
    }
    
    [TestMethod]
    public void GetHashCode_DistintoEmail_Distinto()
    {
        var u1 = new User("A", "B", "test1@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test2@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.AreNotEqual(u1.GetHashCode(), u2.GetHashCode());
    }
    
}
