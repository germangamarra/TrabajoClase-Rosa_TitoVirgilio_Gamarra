using Domain;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Services.DTOs;

namespace Services;

public class SessionManager
{
    
    private UserDTO _currentUser;

    private bool _lowStockNotification;
    
    public bool LowStockNotificationsInitialized
    {
        get { return _lowStockNotification; }
        set { _lowStockNotification = value; }
    }
    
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
        return _currentUser != null && _currentUser.Role == Role.Admin;
    }

    public bool IsOperario()
    {
        return _currentUser != null && _currentUser.Role == Role.Operario;
    }



    public string GetRoleName()
    {
        return _currentUser?.Role.ToString() ?? "Desconocido";
    }

    
    public string GetCurrentUserName()
    {
        return _currentUser != null
            ? $"{_currentUser.Name} {_currentUser.Surname}"
            : "Desconocido";
    }

    public string GetCurrentUserEmail()
    {
        return _currentUser?.Email ?? "anonimo@mail.com";
    }

    public bool IsRevisor()
    {
        return _currentUser != null && _currentUser.Role == Role.Revisor;
    }

    public UserDTO? GetCurrentUser()
    {
        return _currentUser;
    }
    
    public void SetLowStockNotificationFlag(bool flag)
    {
        _lowStockNotification = flag;
    }
    
}