namespace Domain;

public class Usuario
{
    public string Nombre { get; private set; }
    public string Apellido { get; private set; }
    public string Email { get; private set; }
    public DateTime FechaNacimiento { get; private set; }
    public string Contrasenia { get; private set; }

        public Usuario(string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasenia)
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            FechaNacimiento = fechaNacimiento;
            Contrasenia = contrasenia;
        }
}