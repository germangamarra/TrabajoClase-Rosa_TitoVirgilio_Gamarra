namespace Services.Test;
using Services;
using Domain;
using Repository;

[TestClass]
public class UserServiceTest
{
    private UserRepository repoUser = null!;
    private UserService _service ;  
    
    [TestInitialize]
    public void Setup()
    {
        var sqlContext = Repository.Tests.ContextFactory.SqlContextFactory.CreateInMemoryContext();
        repoUser = new UserRepository(sqlContext);
        _service = new UserService(repoUser);
    }
    
    [TestMethod]
    public void AddUser_ShouldAddUserToRepository()
    {
        _service.AddUser(
            "Juan",
            "Pérez",
            "juan@mail.com",
            new DateTime(1990, 1, 1),
            "Pass123!",
            Role.Admin
        );

        var users = repoUser.GetUsers();

        Assert.AreEqual(2, users.Count);

        var u = users[1];
        Assert.AreEqual("Juan", u.Name);
        Assert.AreEqual("Pérez", u.Surname);
        Assert.AreEqual("juan@mail.com", u.Email);
        Assert.AreEqual(Role.Admin, u.Role);
    }

    [TestMethod]
    public void CreateUser_WhenValidUser_ShouldAddToRepository()
    { 
        var service = new UserService(repoUser);
        string name = "Juan";
        string surname = "Pérez";
        string email = "juanperez@mail.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";

      
        service.CreateUser(name, surname, email, date, password, Role.Admin);

        var users = service.GetAllUsers();
        Assert.AreEqual(2, users.Count);
        Assert.AreEqual("Juan", users[1].Name);
        Assert.AreEqual(Role.Admin, users[1].Role);
    }

    [TestMethod]
    public void CreateUser_WhenInvalidData_ShouldThrow_AndNotAddToRepository()
    {
        var service = new UserService(repoUser);

        Assert.ThrowsException<ArgumentException>(() =>
            service.CreateUser("", "Perez", "juan@mail.com", DateTime.Now, "pass", Role.Admin));

        Assert.AreEqual(1, repoUser.GetUsers().Count);
    }

    [TestMethod]
    public void GetUser_WhenEmailIsValid_ShouldReturnUser()
    {
        var service = new UserService(repoUser);
        string name = "Juan";
        string surname = "Pérez";
        string email = "juanperez@mail.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";

        service.CreateUser(name, surname, email, date, password, Role.Admin);

        Assert.AreEqual(service.GetUser(email).Email, email);
    }

    [TestMethod]
    public void GetUser_WhenEmailAndPasswordAreValid_ShouldReturnTrue()
    {
        var service = new UserService(repoUser);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";

        service.CreateUser(name, surname, email, date, password, Role.Revisor);

        Assert.AreEqual(service.UserValid(email, password), true);
    }

    [TestMethod]
    public void GetUser_WhenEmailIsValidAndPasswordIsInvalid_ShouldReturnFalse()
    {
        var service = new UserService(repoUser);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";

        service.CreateUser(name, surname, email, date, password, Role.Revisor);

        Assert.AreEqual(service.UserValid(email, "Pepe2025"), false);
    }
    [TestMethod]
    public void GetUser_WhenUserDoesNotExist_ShouldReturnNull()
    {
        var user = _service.GetUser("no@mail.com");
        Assert.IsNull(user);
    }

    [TestMethod]
    public void DeleteUser_WhenUserExists_ShouldRemoveUser()
    {
        _service.CreateUser(
            "Juan",
            "Perez",
            "delete@mail.com",
            new DateTime(2000,1,1),
            "Ort2025!",
            Role.Revisor
        );

        _service.DeleteUser("delete@mail.com");

        Assert.IsNull(_service.GetUser("delete@mail.com"));
        Assert.AreEqual(1, repoUser.GetUsers().Count); // No 0: queda el admin seed
    }



    [TestMethod]
    public void DeleteUser_WhenUserDoesNotExist_ShouldNotFail()
    {
       Assert.ThrowsException<ArgumentException>(() =>
        _service.DeleteUser("nonexistent@mail.com"));
     
    }


    [TestMethod]
    public void GetUser_WhenEmailAndPasswordAreInvalid_ShouldReturnFalse()
    {
        var service = new UserService(repoUser);
        Assert.AreEqual(service.UserValid("email@email.com", "Pepe2025"), false);
    }

    [TestMethod]
    public void UpdateUser_WhenValidData_ShouldUpdateInRepository()
    {
        var service = new UserService(repoUser);
        string name = "Juan";
        string surname = "Pérez";
        string email = "email@email.com";
        var date = new DateTime(2000, 12, 31);
        string password = "Ort2025!";

        service.CreateUser(name, surname, email, date, password, Role.Revisor);
        
        service.UpdateUser("Pepe", surname, email, date, password, Role.Revisor, email);
        Assert.AreEqual(service.GetUser(email).Name, "Pepe");
    }
    
    
}
