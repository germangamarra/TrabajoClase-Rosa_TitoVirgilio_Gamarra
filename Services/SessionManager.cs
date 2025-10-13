using Domain;
using Services.DTOs;

namespace Services;

public class SessionManager
{
    private UserDTO _user = null;
    
    public void Login(UserDTO user)
    {
        _user = user;
    }
    
    public void Logout()
    {
        _user = null;
    }
    
    public bool GetRole()
    {
        bool error = _user==null;
        if (error)
        {
            return false;
        }

        return _user.Role;
    }
}