namespace Domain;

public class Usuario
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string Contrasenia { get; set; }

        public Usuario(string nombre, string apellido, string email, DateTime fechaNacimiento, string contrasenia)
        {
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            FechaNacimiento = fechaNacimiento;
            Contrasenia = contrasenia;
        }
        public Usuario()
        {
        }
}