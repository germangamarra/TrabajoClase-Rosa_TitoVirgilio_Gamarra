namespace Services.Test;
using Services;
using Domain;
using Repository;

[TestClass]
public class UserServiceTest
{
    [TestMethod]
    public void CreateUser_WhenValidUser_ShouldAddToRepository()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        string name = "Juan";
        string surname = "Pérez";
        string email = "juanperez@mail.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";
        bool role = false;

        service.CreateUser(name, surname, email, date, password, role);

        var users = service.GetAllUsers();
        //Siempre creo un usuario admin por defecto en el repositorio;
        Assert.AreEqual(2, users.Count);
        Assert.AreEqual("Juan", users[1].Nombre);
    }

    [TestMethod]
    public void CreateUser_WhenInvalidData_ShouldThrow_AndNotAddToRepository()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);


        Assert.ThrowsException<ArgumentException>(() =>
            service.CreateUser("", "Perez", "juan@mail.com", DateTime.Now, "pass", false));

        Assert.AreEqual(1, repository.GetUsers().Count);
    }

    [TestMethod]
    public void GetUser_WhenEmailIsValid_ShouldReturnUser()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        string name = "Juan";
        string surname = "Pérez";
        string email = "juanperez@mail.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";
        bool role = false;

        service.CreateUser(name, surname, email, date, password, role);

        Assert.AreEqual((service.GetUser(email)).Email, email);
    }

    [TestMethod]
    public void GetUser_WhenEmailAndPasswordAreValid_ShouldReturnTrue()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";
        bool role = false;

        service.CreateUser(name, surname, email, date, password, role);

        Assert.AreEqual(service.UserValid(email, password), true);
    }

    [TestMethod]
    public void GetUser_WhenEmailIsValidAndPasswordIsInvalid_ShouldReturnFalse()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";
        bool role = false;

        service.CreateUser(name, surname, email, date, password, role);

        Assert.AreEqual(service.UserValid(email, "Pepe2025"), false);
    }

    [TestMethod]
    public void GetUser_WhenEmailAndPasswordAreInvalid_ShouldReturnFalse()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        Assert.AreEqual(service.UserValid("email@email.com", "Pepe2025"), false);
    }

    [TestMethod]
    public void updateUser_WhenValidData_ShouldUpdateInRepository()
    {
        var repository = new UserRepository();
        var service = new UserService(repository);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";
        bool role = false;
        
        service.CreateUser(name, surname, email, date, password, role);
        
        var user = service.GetUser(email);
        user.Nombre = "Pepe";
        service.UpdateUser(user,email);
        Assert.AreEqual(service.GetUser(email).Nombre, "Pepe");
    }
}
