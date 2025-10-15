using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Repository.Tests;
using Repository;
using Domain;

[TestClass]
public class DeteccionRepositoryTest
{
    [TestMethod]
    public void GuardarDeteccion_AgregaElemento()
    {
        var repo = new DeteccionRepository();
        var resultado = new DeteccionResultado(/* inicializa con datos válidos */);

        repo.GuardarDeteccion(resultado);

        Assert.IsTrue(repo.ObtenerTodas().Contains(resultado));
    }

    [TestMethod]
    public void EliminarDeteccion_EliminaElemento()
    {
        var repo = new DeteccionRepository();
        var resultado = new DeteccionResultado(/* inicializa con datos válidos */);
        repo.GuardarDeteccion(resultado);

        repo.EliminarDeteccion(resultado);

        Assert.IsFalse(repo.ObtenerTodas().Contains(resultado));
    }

    [TestMethod]
    public void Limpiar_EliminaTodos()
    {
        var repo = new DeteccionRepository();
        repo.GuardarDeteccion(new DeteccionResultado(/* datos */));
        repo.GuardarDeteccion(new DeteccionResultado(/* datos */));

        repo.Limpiar();

        Assert.AreEqual(0, repo.ObtenerTodas().Count);
    }
}
