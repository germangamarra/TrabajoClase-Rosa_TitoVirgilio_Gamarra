using Domain;

namespace Repository;

public class DeteccionRepository
{
    private readonly List<DeteccionResultado> _detecciones = new();

    public void SaveDetection(DeteccionResultado result)
    {
        bool yaExiste = _detecciones.Any(d =>
            (d.Item1.Id == result.Item1.Id && d.Item2.Id == result.Item2.Id) ||
            (d.Item1.Id == result.Item2.Id && d.Item2.Id == result.Item1.Id));

        if (!yaExiste)
            _detecciones.Add(result);
    }

    public List<DeteccionResultado> GetAllDetects()
    {
        return _detecciones;
    }

    public bool SearchIdInDetections(int id)
    {
        return _detecciones.Any(d => d.Item1.Id == id || d.Item2.Id == id);
    }
    public void DeleteDetection(DeteccionResultado result)
    {
        _detecciones.Remove(result);
    }

    public void CleanDetect()
    {
        _detecciones.Clear();
    }
}