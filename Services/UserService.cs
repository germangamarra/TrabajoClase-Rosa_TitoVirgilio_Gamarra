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
    public UserDTO CreateUser(string firstName, string lastName, string email, DateTime birthDate, string password, Role Role)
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
    public void AddUser(User user)
    {
        _users.Add(user);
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
    
    public void UpdateUser(User userWithUpdatedData, string oldEmail)
    {
        _users.UpdateUser(userWithUpdatedData,oldEmail);
    }
}