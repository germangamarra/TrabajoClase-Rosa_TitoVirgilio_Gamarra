using Domain;

namespace Repository;

public class DeteccionRepository
{
    private readonly List<DeteccionResultado> _detecciones = new();

    public void GuardarDeteccion(DeteccionResultado resultado)
    {
        bool yaExiste = _detecciones.Any(d =>
            (d.Item1.Id == resultado.Item1.Id && d.Item2.Id == resultado.Item2.Id) ||
            (d.Item1.Id == resultado.Item2.Id && d.Item2.Id == resultado.Item1.Id));

        if (!yaExiste)
            _detecciones.Add(resultado);
    }

    public List<DeteccionResultado> ObtenerTodas()
    {
        return _detecciones;
    }

    public bool SearchIdInDetections(int Id)
    {
        return _detecciones.Any(d => d.Item1.Id == Id || d.Item2.Id == Id);
    }
    public void EliminarDeteccion(DeteccionResultado resultado)
    {
        _detecciones.Remove(resultado);
    }

    public void Limpiar()
    {
        _detecciones.Clear();
    }
}