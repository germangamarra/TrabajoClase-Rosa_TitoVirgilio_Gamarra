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
    
    [TestMethod]
    public void DeleteUser_LastAdmin_ShouldThrowException()
    {
        var repo = new UserRepository();
        var admin = repo.Find("admin@admin.com");
    
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            repo.DeleteUser(admin.Email);
        });
    
        Assert.AreEqual("Cannot delete the last admin user.", ex.Message);
    }

    [TestMethod]
    public void UpdateUser_EmailAlreadyExists_ShouldThrowException()
    {
        var repo = new UserRepository();
        var u1 = new User("Juan","P","juan@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("Pedro","G","pedro@mail.com", DateTime.Now.AddYears(-25), "Xyz123!@", Role.Editor);
        repo.Add(u1);
        repo.Add(u2);

        var updatedUser = new User("Juan","P","pedro@mail.com", DateTime.Now.AddYears(-20), "ContraseñaNoCambio123!__", Role.Admin);
    
        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            repo.UpdateUser(updatedUser, "juan@mail.com");
        });
        Assert.AreEqual("Email already exists", ex.Message);
    }

    [TestMethod]
    public void UpdateUser_LastAdminChangingRole_ShouldThrowException()
    {
        var repo = new UserRepository();

        // Agregar el admin que vamos a testear antes de eliminar el por defecto
        var admin = new User("Admin","A","admin2@admin.com", DateTime.Now, "Abc123!@", Role.Admin);
        repo.Add(admin);

        // Ahora sí eliminar el admin por defecto
        var defaultAdmin = repo.Find("admin@admin.com");
        repo.DeleteUser(defaultAdmin.Email);

        var updatedAdmin = new User("Admin","A","admin2@admin.com", DateTime.Now, "ContraseñaNoCambio123!__", Role.Editor);

        var ex = Assert.ThrowsException<ArgumentException>(() =>
        {
            repo.UpdateUser(updatedAdmin, "admin2@admin.com");
        });
        Assert.AreEqual("There should be at least one admin.", ex.Message);
    }


    [TestMethod]
    public void UpdateUser_PasswordNotChanged_ShouldKeepOriginal()
    {
        var repo = new UserRepository();
        var user = new User("Juan","P","juan2@mail.com", DateTime.Now.AddYears(-20), "Original1!", Role.Admin);
        repo.Add(user);

        var updated = new User("Juan","P","juan2@mail.com", DateTime.Now.AddYears(-20), "ContraseñaNoCambio123!__", Role.Admin);
        repo.UpdateUser(updated, "juan2@mail.com");

        var result = repo.Find("juan2@mail.com");
        Assert.AreEqual("Original1!", result.Contrasenia);
    }
    [TestMethod]
    public void CountAdmins_ShouldReturnCorrectNumber()
    {
        var repo = new UserRepository();
        Assert.AreEqual(1, repo.CountAdmins()); // admin original

        var admin2 = new User("Admin2","B","admin2@mail.com", DateTime.Now, "Pass123!@", Role.Admin);
        repo.Add(admin2);

        Assert.AreEqual(2, repo.CountAdmins());
    }

}