using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class UserRepositoryTest
{
    [TestMethod]
    public void User_ShouldAddCorrectly(Usuario usuario, List<Usuario> users)
    {
        UserRepository userRepository = new UserRepository();
        userRepository.Add(usuario,users);
        Assert.IsTrue(users.Contains(usuario));
    }
}