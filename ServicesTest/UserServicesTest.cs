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
            string name = "Juan";
            string surname = "Pérez";
            string email = "juanperez@mail.com";
            var date = new DateTime(2000, 12, 31);
            string password = "Ort2025!";
            bool role = false;

            service.CreateUser(name, surname, email, date, password, role);
            
            var users = service.GetAllUsers();
            
            Assert.AreEqual(1, users.Count);
            Assert.AreEqual("Juan", users[0].Nombre);
        }
        
        
            
        }