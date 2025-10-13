using Domain;

namespace Repository;

public class DeteccionRepository
{
    private readonly List<DeteccionResultado> _detecciones = new();

    public void GuardarDeteccion(DeteccionResultado resultado)
    {
        _detecciones.Add(resultado);
    }

    public List<DeteccionResultado> ObtenerTodas()
    {
        return _detecciones;
    }

    public void Limpiar()
    {
        _detecciones.Clear();
    }
}