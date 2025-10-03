using Domain;
namespace Repository;


public class UserRepository
{
    
    private List<User> _users;
    
    
    public UserRepository()
    {
        _users = new List<User>();
    }
    
    public void Add(User usuario)
    {
        _users.Add(usuario);
    }

    public List<User> GetUsers()
    {
        return _users;
    }
    
    public User Find(string email)
    {
        return _users.FirstOrDefault(u => u.Email == email);
    }
    
public void DeleteUser(string email)
    {
        var user = Find(email);
        if (user != null)
        {
            _users.Remove(user);
        }
    }
}