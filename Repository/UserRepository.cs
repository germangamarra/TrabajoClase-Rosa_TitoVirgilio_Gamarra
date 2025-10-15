using Domain;
namespace Repository;


public class UserRepository
{
    
    private List<User> _users;
    
    
    public UserRepository()
    {
        _users = new List<User>();
        User admin = new User("Admin", "Admin", "admin@admin.com", DateTime.Now, "Admin2025!", Role.Admin);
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
        if(user.Role==Role.Admin&& CountAdmins()<=1)
        {
            throw new ArgumentException("Cannot delete the last admin user.");
        }
        if (user != null)
        {
            _users.Remove(user);
        }
    }

    public void UpdateUser(User user, string oldEmail)
    {
        var existingUser = Find(oldEmail);
        if (existingUser == null)
            throw new ArgumentException("User not found.");

        bool sameEmail = oldEmail == user.Email;

        // Validar si es el último admin y se está cambiando a editor
        if (existingUser.Role == Role.Admin && user.Role == Role.Editor && CountAdmins() == 1)
        {
            throw new ArgumentException("There should be at least one admin.");
        }

        if (!sameEmail)
        {
            bool emailExists = _users.Any(u => u.Email == user.Email);
            if (emailExists)
            {
                throw new ArgumentException("Email already exists");
            }
        }

        int indexOfUser = _users.FindIndex(u => u.Email == oldEmail);
        bool PasswordWasNotChanged = "ContraseñaNoCambio123!__" == user.Contrasenia;
        if (PasswordWasNotChanged)
        {
            user.Contrasenia = existingUser.Contrasenia;
        }

        _users[indexOfUser] = user;
    }

    
    public int CountAdmins()
    {
        return _users.Count(u => u.Role==Role.Admin);
    }
}