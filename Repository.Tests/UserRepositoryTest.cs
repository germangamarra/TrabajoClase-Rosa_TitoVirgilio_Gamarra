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
            "juan@",
            new DateTime(2000, 1, 1),
            "Password1!",
            true
        );

        repository.Add(user);

        CollectionAssert.Contains(repository.GetUsers(), user);
    }
    
}