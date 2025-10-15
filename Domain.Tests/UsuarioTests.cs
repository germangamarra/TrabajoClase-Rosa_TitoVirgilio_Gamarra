namespace Domain.Tests;

using Domain;

[TestClass]
public class UsuarioTests
{
    [TestMethod]
    public void CreateUser_WithValidData_ShouldCreateSuccessfully()
    {
        // Arrange
        string Name = "Juan";
        string Surname = "Pérez";
        string email = "juanperez@mail.com";
        var Date = new DateTime(2000, 12, 31);
        string Password = "Ort2025!";
        Role Role = Role.Editor;

        // Act
        User usuario = new User(Name, Surname, email, Date, Password, Role);

        // Assert
        Assert.AreEqual(Name, usuario.Nombre);
        Assert.AreEqual(Surname, usuario.Apellido);
        Assert.AreEqual(email, usuario.Email);
        Assert.AreEqual(new DateTime(2000, 12, 31), usuario.FechaNacimiento);
        Assert.AreEqual(Password, usuario.Contrasenia);
        Assert.AreEqual(Role, usuario.Role);
    }



    [TestMethod]
    public void Equals_MismoEmail_True()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.IsTrue(u1.Equals(u2));
    }

    [TestMethod]
    public void CreateUser_InvalidInputs_ShouldThrowArgumentException()
    {
        var casos = new[]
        {
            new
            {
                Name = "", Surname = "Pérez", Email = "juanperez@mail.com", Date = new DateTime(2000, 12, 31),
                Password = "Ort2025!", Role = Role.Admin, Mensaje = "Name can not be empty"
            },
            new
            {
                Name = "Juan", Surname = "", Email = "juanperez@mail.com", Date = new DateTime(), Password = "Ort2025!",
                Role = Role.Admin, Mensaje = "Surname can not be empty"
            },
            new
            {
                Name = "Juan", Surname = "Perez", Email = "", Date = new DateTime(2000, 12, 31), Password = "1234",
                Role = Role.Editor, Mensaje = "Email must look like: name@mail.com"
            },
            new
            {
                Name = "Juan", Surname = "Perez", Email = "juanperez@mail.com", Date = DateTime.MinValue,
                Password = "Ort2025!", Role = Role.Editor, Mensaje = "Date can not be empty"
            },
            new
            {
                Name = "Juan", Surname = "Perez", Email = "juanperez@mail.com", Date = DateTime.Now.AddMonths(2),
                Password = "Ort2025!", Role = Role.Editor, Mensaje = "Date can not be in the future"
            },
            new
            {
                Name = "Juan", Surname = "Perez", Email = "juanperez@mail.com", Date = new DateTime(2000, 12, 31),
                Password = "", Role = Role.Admin,
                Mensaje =
                    "Password should have one uppercase letter, one lowercase letter, one number, one special character, and be at least 8 characters long"
            },
            // Caso válido
            new
            {
                Name = "Juan", Surname = "Perez", Email = "juanperez@mail.com", Date = new DateTime(2000, 12, 31),
                Password = "Ort2025!", Role = Role.Editor, Mensaje = (string)null
            }
        };

        foreach (var caso in casos)
        {
            if (caso.Mensaje == null)
            {
                // Caso válido: no debe lanzar excepción
                var user = new User(caso.Name, caso.Surname, caso.Email, caso.Date, caso.Password, caso.Role);
                Assert.IsNotNull(user);
            }
            else
            {
                // Caso inválido: debe lanzar excepción
                var ex = Assert.ThrowsException<ArgumentException>(() =>
                {
                    var user = new User(caso.Name, caso.Surname, caso.Email, caso.Date, caso.Password, caso.Role);
                });
                Assert.AreEqual(caso.Mensaje, ex.Message);
            }
        }
    }
    [TestMethod]
    public void IsValidEmail_DeberiaCoincidirConComportamientoMailAddress()
    {
        var mails = new[]
        {
            null,
            "",
            "   ",
            "sinArroba.com",
            "usuario@",
            "@dominio.com",
            "bruno@ mail.com",        // fuerza el catch
            "\"usuario\"@dominio.com",// caso interesante
            "usuario@dominio.com"
        };

        foreach (var mail in mails)
        {
            bool expected;
            if (string.IsNullOrWhiteSpace(mail))
            {
                expected = false;
            }
            else
            {
                var trimmed = mail.Trim();
                var regex = new System.Text.RegularExpressions.Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (!regex.IsMatch(trimmed))
                {
                    expected = false;
                }
                else
                {
                    try
                    {
                        var addr = new System.Net.Mail.MailAddress(trimmed);
                        expected = addr.Address == trimmed;
                    }
                    catch
                    {
                        expected = false;
                    }
                }
            }

            var actual = User.IsValidEmail(mail);
            Assert.AreEqual(expected, actual, $"Mismatch for '{mail ?? "null"}' (expected {expected} but got {actual})");
        }
    }


    [TestMethod]
    public void Equals_ObjEsNull_False()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        Assert.IsFalse(u1.Equals(null));
    }

    [TestMethod]
    public void Equals_ObjNoEsUser_False()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        Assert.IsFalse(u1.Equals("un string cualquiera"));
    }

    [TestMethod]
    public void Equals_DistintoEmail_False()
    {
        var u1 = new User("A", "B", "uno@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "dos@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.IsFalse(u1.Equals(u2));
    }



[TestMethod]
public void IsValidEmail_DeberiaRetornarFalse_SiRegexNoCoincide()
{
    Assert.IsFalse(User.IsValidEmail("sinArroba.com"));
    Assert.IsFalse(User.IsValidEmail("usuario@"));
    Assert.IsFalse(User.IsValidEmail("@dominio.com"));
}




[TestMethod]
public void IsValidEmail_DeberiaRetornarTrue_SiEmailValido()
{
    Assert.IsTrue(User.IsValidEmail("usuario@dominio.com"));
}
    
    [TestMethod]
    public void GetHashCode_MismoEmail_Igual()
    {
        var u1 = new User("A", "B", "test@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.AreEqual(u1.GetHashCode(), u2.GetHashCode());
    }
    
    [TestMethod]
    public void GetHashCode_DistintoEmail_Distinto()
    {
        var u1 = new User("A", "B", "test1@mail.com", DateTime.Now.AddYears(-20), "Abc123!@", Role.Admin);
        var u2 = new User("C", "D", "test2@mail.com", DateTime.Now.AddYears(-30), "Xyz456!@", Role.Editor);
        Assert.AreNotEqual(u1.GetHashCode(), u2.GetHashCode());
    }
    
    
    [TestMethod]
    public void IsValidPassword_TestCases()
    {
        Assert.IsFalse(User.IsValidPassword(null)); // nulo
        Assert.IsFalse(User.IsValidPassword("")); // vacío
        Assert.IsFalse(User.IsValidPassword("      ")); // espacios
        Assert.IsFalse(User.IsValidPassword("abc123!@")); // sin mayúscula
        Assert.IsFalse(User.IsValidPassword("ABC123!@")); // sin minúscula
        Assert.IsFalse(User.IsValidPassword("Abcdef!@")); // sin número
        Assert.IsFalse(User.IsValidPassword("Abc12345")); // sin especial
        Assert.IsFalse(User.IsValidPassword("Ab1!")); // menos de 8 caracteres
        Assert.IsTrue(User.IsValidPassword("Abc123!@")); // válido
    }

    [TestMethod]
    public void IsValidEmail_DeberiaRetornarFalse_SiEsNullOVacio()
    {
        Assert.IsFalse(User.IsValidEmail(null));
        Assert.IsFalse(User.IsValidEmail(" "));
    }

    [TestMethod]
    public void IsValidEmail_DeberiaRetornarFalse_SiNoCumpleRegex()
    {
        Assert.IsFalse(User.IsValidEmail("bruno@"));
        Assert.IsFalse(User.IsValidEmail("bruno@@mail.com"));
    }

    [TestMethod]
    public void IsValidEmail_DeberiaRetornarTrue_SiEsValido()
    {
        Assert.IsTrue(User.IsValidEmail("bruno@mail.com"));
    }

    [TestMethod]
    public void IsValidEmail_DeberiaRetornarFalse_SiMailAddressLanzaExcepcion()
    {
        // Caso raro pero cubre el try/catch
        Assert.IsFalse(User.IsValidEmail("bruno@ mail.com"));
    }
}
