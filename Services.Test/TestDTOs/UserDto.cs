namespace Services.Test.TestDTOs;

[TestClass]
public class UserDto
{
    [TestMethod]
    public void UserDTO_Should_Return_Correct_Data()
    {
       
        string nombre = "Juan";
        string apellido = "Pérez";
        string email = "juanperez@mail.com";
        DateTime fecha = new DateTime(2000, 12, 31);
        bool role = false;

       
        var dto = new UserDto
        {
            Nombre = nombre,
            Apellido = apellido,
            Email = email,
            FechaNacimiento = fecha,
            Role = role
        };

        Assert.AreEqual(nombre, dto.Nombre);
        Assert.AreEqual(apellido, dto.Apellido);
        Assert.AreEqual(email, dto.Email);
        Assert.AreEqual(fecha, dto.FechaNacimiento);
        Assert.AreEqual(role, dto.Role);
    }
}