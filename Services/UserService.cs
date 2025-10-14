using Domain;
using Repository;
using Services.DTOs;

namespace Services;

public class UserService
{
    private UserRepository _users;
    
    public UserService(UserRepository users)
    {
        _users = users;
    }

    public List<UserDTO> GetAllUsers()
    {
        List<User> list = _users.GetUsers();
        List<UserDTO> userDTOs = new List<UserDTO>();
        foreach (var user in list)
        {
            UserDTO dto = new UserDTO();
            dto.Nombre = user.Nombre;
            dto.Apellido = user.Apellido;
            dto.Email = user.Email;
            dto.FechaNacimiento = user.FechaNacimiento;
            dto.Role = (user.Role == Role.Admin);
            userDTOs.Add(dto);
        }
        return userDTOs;
    }
    public UserDTO CreateUser(string firstName, string lastName, string email, DateTime birthDate, string password, bool Role)
    {
        var u = new User(firstName, lastName, email, birthDate, password, Role);
        AddUser(u);
        UserDTO dto = new UserDTO(); 
        dto.Nombre = u.Nombre;
        dto.Apellido = u.Apellido;
        dto.Email = u.Email;
        dto.FechaNacimiento = u.FechaNacimiento;
        dto.Role = u.Role == Role.Admin;
        return dto;
    }
    public void AddUser( string _name, string _surname, string _email, DateTime _birthDate, string _password, bool _Role)
    {
        User newUser = new User(_name, _surname, _email, _birthDate, _password, _Role ? Role.Admin : Role.Editor);
        _users.Add(newUser);
    }
    
    public UserDTO GetUser(string email)
    {
        
        User u = _users.Find(email);
        UserDTO dto = new UserDTO();
        dto.Nombre = u.Nombre;
        dto.Apellido = u.Apellido;
        dto.Email = u.Email;
        dto.FechaNacimiento = u.FechaNacimiento;
        dto.Role = u.Role == Role.Admin;
        return dto;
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
    
    public void UpdateUser(string name, string surname, string email, DateTime date, string password, bool role, string oldEmail)
    {
        var userWithUpdatedData = new User(name, surname, email, date, password, role ? Role.Admin : Role.Editor);
        _users.UpdateUser(userWithUpdatedData,oldEmail);
    }
}