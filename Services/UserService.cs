using Domain;
using Repository;

namespace Services;

public class UserService
{
    private UserRepository _users;
    
    public UserService(UserRepository users)
    {
        _users = users;
    }

    public List<User> GetAllUsers()
    {
        return _users.GetUsers();
    }
    public User CreateUser(string firstName, string lastName, string email, DateTime birthDate, string password, Role Role)
    {
        var user = new User(firstName, lastName, email, birthDate, password, Role);
        AddUser(user);
        return user;
    }
    public void AddUser(User user)
    {
        _users.Add(user);
    }
    
    public User GetUser(string email)
    {
        return _users.Find(email);
    }
    
    public bool UserValid(string email, string password)
    {
        var user = _users.Find(email);
        if (user != null && user.Contrasenia == password)
        {
            return true;
        }
        return false;
    }
    
    public void DeleteUser(string email)
    {
        _users.DeleteUser(email);
    }
    
    public void UpdateUser(User userWithUpdatedData, string oldEmail)
    {
        _users.UpdateUser(userWithUpdatedData,oldEmail);
    }
}