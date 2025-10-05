using Domain;
namespace Repository;


public class UserRepository
{
    
    private List<User> _users;
    
    
    public UserRepository()
    {
        _users = new List<User>();
        User admin = new User("Admin", "Admin", "admin@admin.com", DateTime.Now, "Admin2025!", true);
        Add(admin);
    }
    
    public void Add(User usuario)
    {
        bool emailExists = _users.Any(u => u.Email == usuario.Email);
        if (emailExists)
        {
            throw new ArgumentException("Email already exists");
        }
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

    public void UpdateUser(User user, string oldEmail)
    {
        bool sameEmail = oldEmail == user.Email;
        if (!sameEmail)
        {
            bool emailExists = _users.Any(u => u.Email == user.Email);
            if (emailExists)
            {
                throw new ArgumentException("Email already exists");
            }
        }
        
        int indexOfUser = _users.FindIndex(u => u.Email == oldEmail);
        _users[indexOfUser] = user;
    }
}