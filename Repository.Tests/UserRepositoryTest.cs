using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class UserRepositoryTest
{

    [TestMethod]
    public void User_ShouldAddCorrectly()
    {
        var repository = new UserRepository();

        var user = new User(
            "Juan",
            "Pérez",
            "juan@correo.com",
            new DateTime(2000, 1, 1),
            "Password1!",
            Role.Admin
        );

        repository.Add(user);

        CollectionAssert.Contains(repository.GetUsers(), user);
    }

    [TestMethod]
    public void UserFind_ShouldReturnCorrectUser()
    {
        var repository = new UserRepository();

        var user = new User(
            "Juan",
            "Pérez",
            "juan@correo.com",
            new DateTime(2000, 1, 1),
            "Password1!",
            Role.Admin
        );

        repository.Add(user);

        var foundUser = repository.Find("juan@correo.com");

        Assert.IsNotNull(foundUser);
        Assert.AreEqual(user.Email, foundUser.Email);
        Assert.AreEqual(user.Nombre, foundUser.Nombre);
        Assert.AreEqual(user.Apellido, foundUser.Apellido);
    }

    [TestMethod]
    public void UserDelete_ShouldRemoveUser()
    {
        var repository = new UserRepository();
        var user = new User(
            "Juan",
            "Pérez",
            "juan@correo.com",
            new DateTime(2000, 1, 1),
            "Password1!",
            Role.Admin
        );
        repository.Add(user);
        repository.DeleteUser("juan@correo.com");
        CollectionAssert.DoesNotContain(repository.GetUsers(), user);
        
    }

    [TestMethod]
    public void repeatedEmail_ShouldNotAddUser()
    {
        var repository = new UserRepository();

        var user1 = new User(
            "Juan",
            "Pérez",
            "juan@juan.com",
            new DateTime(2000, 1, 1),
            "Password1!",
            Role.Admin
        );
        var user2 = new User(
            "Pedro",
            "Gomez",
            "juan@juan.com",
            new DateTime(1995, 5, 5),
            "Password2@",
            Role.Editor
        );
        repository.Add(user1);
       
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            repository.Add(user2);
        });
        Assert.AreEqual("Email already exists", ex.Message);
    }
}