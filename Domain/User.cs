using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Domain;
public enum Role
{
    Admin,
    Revisor,
    Operario
}
public class User
{
    public int Id { get; set; }  

    private string _name;
    private string _surname;
    private string _email;
    private DateTime _date;
    private string _password;
    private Role _role;

    protected User() { }
    
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Name can not be empty");
            _name = value;
        }
    }

    public string Surname {
        get => _surname;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Surname can not be empty");
            _surname = value;
        }
        
    }

    public string Email
    {
        get => _email;
        set
        {
            if (!IsValidEmail(value))
                throw new ArgumentException("Email must look like: name@mail.com");

            _email = value.Trim();
        }
    }

    public static bool IsValidEmail(string mail)
    {
        if (string.IsNullOrWhiteSpace(mail))
            return false;

        mail = mail.Trim();

        // Expresión regular básica para email
        var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        if (!regex.IsMatch(mail))
            return false;

        try
        {
            var addr = new MailAddress(mail);
            return addr.Address == mail;
        }
        catch
        {
            return false;
        }
    }



    public DateTime Birthdate
    {
        get => _date;
        set
        {
            if (value == DateTime.MinValue)
                throw new ArgumentException("Date can not be empty");
            if (value > DateTime.Now)
                throw new ArgumentException("Date can not be in the future");
            _date = value;
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (!IsValidPassword(value))
                throw new ArgumentException("Password should have one uppercase letter, one lowercase letter, one number, one special character, and be at least 8 characters long");
            _password = value;
        }
    }
    
    public static bool IsValidPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password)) return false;
        
        if (password.Length < 8) return false;
        
        bool hasUpper    = Regex.IsMatch(password, "[A-Z]");
        bool hasLower    = Regex.IsMatch(password, "[a-z]");
        bool hasDigit    = Regex.IsMatch(password, "[0-9]");
        bool hasSpecial  = Regex.IsMatch(password, "[^a-zA-Z0-9]");

        return hasUpper && hasLower && hasDigit && hasSpecial;
    }
   
    public Role Role
    {
        get => _role;
        set => _role = value;
    }
    

        public User(string name, string surname, string email, DateTime birthdate, string password, Role role) {
            Name = name;
            Surname = surname;
            Email = email;
            Birthdate = birthdate;
            Password = password;
            Role = role;
        }
    
        public override bool Equals(object obj)
        {
            if (obj is User other)
                return this.Email == other.Email;
            return false;
        }

        public override int GetHashCode()
        {
            return Email.GetHashCode();
        }
        
        
}