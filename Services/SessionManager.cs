using Services.DTOs;

namespace Services;

public class SessionManager
{
    private UserDTO? _currentUser = null;

    public void Login(UserDTO user)
    {
        _currentUser = user ?? throw new ArgumentNullException(nameof(user));
    }

    public void Logout()
    {
        _currentUser = null;
    }

    public bool IsLoggedIn()
    {
        return _currentUser != null;
    }
    
    public bool IsAdmin()
    {
        return _currentUser != null && _currentUser.Role;
    }

    public bool GetRole()
    {
        return IsAdmin();
    }

    
    public string GetCurrentUserName()
    {
        return _currentUser != null
            ? $"{_currentUser.Nombre} {_currentUser.Apellido}"
            : "Desconocido";
    }

    public string GetCurrentUserEmail()
    {
        return _currentUser?.Email ?? "anonimo@mail.com";
    }

    public UserDTO? GetCurrentUser()
    {
        return _currentUser;
    }
}