using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Domain;
public enum Role
{
    Admin,
    Editor
}
public class User
{
    
    private string _nombre;
    private string _apellido;
    private string _email;
    private DateTime _fecha;
    private string _contrasenia;
    private Role _role;


    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Name can not be empty");
            _nombre = value;
        }
    }

    public string Apellido {
        get => _apellido;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Surname can not be empty");
            _apellido = value;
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



    public DateTime FechaNacimiento
    {
        get => _fecha;
        set
        {
            if (value == DateTime.MinValue)
                throw new ArgumentException("Date can not be empty");
            if (value > DateTime.Now)
                throw new ArgumentException("Date can not be in the future");
            _fecha = value;
        }
    }

    public string Contrasenia
    {
        get => _contrasenia;
        set
        {
            if (!IsValidPassword(value))
                throw new ArgumentException("Password should have one uppercase letter, one lowercase letter, one number, one special character, and be at least 8 characters long");
            _contrasenia = value;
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
    

        public User(string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasenia, Role role) {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            FechaNacimiento = fechaNacimiento;
            Contrasenia = contrasenia;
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