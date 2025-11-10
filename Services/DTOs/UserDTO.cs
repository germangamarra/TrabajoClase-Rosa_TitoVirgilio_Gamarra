using Domain;

namespace Services.DTOs;
using Services;
public class UserDTO
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public DateTime Birthdate { get; set; }
    public Role Role {get; set; }
    
}