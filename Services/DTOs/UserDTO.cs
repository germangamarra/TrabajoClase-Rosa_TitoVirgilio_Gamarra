namespace Services.DTOs;
using Services;
public class UserDTO
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public bool Role { get; set; }
    
}