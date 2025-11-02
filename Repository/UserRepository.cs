using Domain;
using Microsoft.Data.SqlClient;

namespace Repository;


public class UserRepository
{

    private SqlContext _context;
    
    
      public UserRepository(SqlContext context)
       {
           _context = context ?? throw new ArgumentNullException(nameof(context));
   
           // Crear un admin por defecto si no existe ninguno
           if (!_context.Users.Any(u => u.Role == Role.Admin))
           {
               var admin = new User("Admin", "Admin", "admin@admin.com", DateTime.Now, "Admin2025!", Role.Admin);
               _context.Users.Add(admin);
               _context.SaveChanges();
           }
       }

       public UserRepository()
       {
           throw new NotImplementedException();
       }
       
       public void Add(User user)
    {
        bool emailExists = _context.Users.Any(u => u.Email == user.Email);
        if (emailExists)
        {
            throw new ArgumentException("Email already exists");
        }
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public List<User> GetUsers()
    {
       return _context.Users.ToList();

    }
    
    public User? Find(string email)
    {
        return _context.Users.FirstOrDefault(u => u.Email == email);
    }
    
    public void DeleteUser(string email)
    {
        var user = Find(email);
        if (user == null)
            throw new ArgumentException("User not found.");

        if (user.Role == Role.Admin && CountAdmins() <= 1)
            throw new ArgumentException("Cannot delete the last admin user.");

        _context.Users.Remove(user);
        _context.SaveChanges();
    }

    public void UpdateUser(User user, string oldEmail)
    {
        var existingUser = Find(oldEmail);
        if (existingUser == null)
            throw new ArgumentException("User not found.");

        bool sameEmail = string.Equals(oldEmail, user.Email, StringComparison.OrdinalIgnoreCase);

        if (existingUser.Role == Role.Admin && user.Role == Role.Editor && CountAdmins() == 1)
            throw new ArgumentException("There should be at least one admin.");

        if (!sameEmail)
        {
            bool emailExists = _context.Users.Any(u => u.Email == user.Email && u.Email != oldEmail);
            if (emailExists)
                throw new ArgumentException("Email already exists");
        }

        // Actualizar propiedades (sin reemplazar la referencia de EF)
        existingUser.Name = user.Name;
        existingUser.Surname = user.Surname; // ajustar según propiedades reales
        existingUser.Email = user.Email;
        existingUser.Role = user.Role;
        // Si la contraseña no cambió, se usa la existente; si cambió, reemplazarla
        bool passwordWasNotChanged = "ContraseñaNoCambio123!__" == user.Password;
        if (!passwordWasNotChanged)
            existingUser.Password = user.Password;

        _context.Users.Update(existingUser);
        _context.SaveChanges();
    }

    
    public int CountAdmins()
    {
        return _context.Users.Count(u => u.Role==Role.Admin);
    }
}