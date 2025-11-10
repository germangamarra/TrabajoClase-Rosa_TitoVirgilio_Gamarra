using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class UserService
{
    private readonly UserRepository _users;

    public UserService(UserRepository users)
    {
        _users = users;
    }

    // Obtiene todos los usuarios y los convierte a DTOs
    public List<UserDTO> GetAllUsers()
    {
        List<User> list = _users.GetUsers();
        List<UserDTO> userDTOs = new();

        foreach (var user in list)
        {
            UserDTO dto = new UserDTO
            {
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                Birthdate = user.Birthdate,
                Role = user.Role // ✅ ahora se asigna directamente como enum
            };
            userDTOs.Add(dto);
        }

        return userDTOs;
    }

    // Crea un nuevo usuario
    public UserDTO CreateUser(string firstName, string lastName, string email, DateTime birthDate, string password, Role role)
    {
        AddUser(firstName, lastName, email, birthDate, password, role);

        return new UserDTO
        {
            Name = firstName,
            Surname = lastName,
            Email = email,
            Birthdate = birthDate,
            Role = role
        };
    }

    // Agrega usuario a repositorio
    public void AddUser(string name, string surname, string email, DateTime birthDate, string password, Role role)
    {
        User newUser = new(name, surname, email, birthDate, password, role);
        _users.Add(newUser);
    }

    // Obtiene usuario por email
    public UserDTO GetUser(string email)
    {
        User u = _users.Find(email);
        if (u == null)
            return null;

        return new UserDTO
        {
            Name = u.Name,
            Surname = u.Surname,
            Email = u.Email,
            Birthdate = u.Birthdate,
            Role = u.Role // ✅ enum directo
        };
    }

    // Valida login
    public bool UserValid(string email, string password)
    {
        var user = _users.Find(email);
        return user != null && user.Password == password;
    }

    // Elimina usuario
    public void DeleteUser(string email)
    {
        _users.DeleteUser(email);
    }

    // Actualiza usuario
    public void UpdateUser(string name, string surname, string email, DateTime date, string password, Role role, string oldEmail)
    {
        var updatedUser = new User(name, surname, email, date, password, role);
        _users.UpdateUser(updatedUser, oldEmail);
    }
}
