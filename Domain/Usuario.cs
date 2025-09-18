using System.Net.Mail;

namespace Domain;

public class Usuario
{
    private string _nombre;
    private string _apellido;
    private string _email;
    private DateTime _fecha;
    private string _contrasenia;
    private bool _role;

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

    private static bool IsValidEmail(string mail)
    {
        if (string.IsNullOrWhiteSpace(mail))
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
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Password can not be empty");
            _contrasenia = value;
        }
    }
    public bool Role
    {
        get => _role;
        set
        {
            _role = value;
        }
    }

        public Usuario(string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasenia, bool  role)
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            FechaNacimiento = fechaNacimiento;
            Contrasenia = contrasenia;
            Role = role;
        }
    
}