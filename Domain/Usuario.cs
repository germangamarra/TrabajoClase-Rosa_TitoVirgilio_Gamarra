namespace Domain;

public class Usuario
{
    private string nombre;
    private string apellido;
    private string email;
    private DateTime fecha;
    private string contrasenia;

    public string Nombre
    {
        get => nombre;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Name can not be empty");
            nombre = value;
        }
    }

    public string Apellido {
        get => apellido;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Surname can not be empty");
            apellido = value;
        }
        
    }

    public string Email
    {
        get => email;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Email can not be empty");
            email = value;
        }
    }
// 
    public DateTime FechaNacimiento
    {
        get => fecha;
        set
        {
            if (value == DateTime.MinValue)
                throw new ArgumentException("Date can not be empty");
            if (value > DateTime.Now)
                throw new ArgumentException("Date can not be in the future");
            fecha = value;
        }
    }

    public string Contrasenia
    {
        get => contrasenia;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Password can not be empty");
            contrasenia = value;
        }
    }

        public Usuario(string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasenia)
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            FechaNacimiento = fechaNacimiento;
            Contrasenia = contrasenia;
        }
    
}