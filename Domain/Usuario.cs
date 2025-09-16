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
                throw new ArgumentException("El Nombre no puede estar vacío.");
            nombre = value;
        }
    }

    public string Apellido {
        get => apellido;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("El Apellido no puede estar vacío.");
            apellido = value;
        }
        
    }

    public string Email
    {
        get => email;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("El Email no puede estar vacío.");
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
                throw new ArgumentException("La Fecha no puede estar vacía.");
            if (value > DateTime.Now)
                throw new ArgumentException("La fecha no puede ser en el futuro.");
            fecha = value;
        }
    }

    public string Contrasenia
    {
        get => contrasenia;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("La contraseña no puede estar vacía.");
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