using Domain;
namespace Services;

public class SessionManager
{
    private User _user = null;
    
    public void Login(User user)
    {
        _user = user;
    }
    
    public void Logout()
    {
        _user = null;
    }
    
    public bool GetRole()
    {
        return _user.Role;
    }
}