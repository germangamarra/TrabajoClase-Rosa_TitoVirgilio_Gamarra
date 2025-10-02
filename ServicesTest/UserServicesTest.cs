using Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;
using Repository;

namespace ServicesTest;
    
[TestClass]
    
    public class UserServicesTests
    {
        [TestMethod]
        public void CreateUser_WhenValidUser_ShouldAddToRepository()
        {
            var repository = new UserRepository();
            var service = new UserService(repository);
            string Name = "Juan";
            string Surname = "Pérez";
            string email = "juanperez@mail.com";
            var Date = new DateTime(2000, 12, 31);
            string Password = "Ort2025!";
            bool Role = false;

            service.CreateUser(Name, Surname, email, Date, Password, Role);
            
            var users = service.GetAllUsers();
            
            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("Juan", users[0].Name);
        }