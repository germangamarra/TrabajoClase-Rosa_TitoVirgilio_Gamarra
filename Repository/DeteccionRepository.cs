using Domain;

namespace Repository;

public class DeteccionRepository
{
    private SqlContext _context;
    public void SaveDetection(DeteccionResultado result)
    {
        bool yaExiste = _context.DeteccionResultados.Any(d =>
            (d.Item1.Id == result.Item1.Id && d.Item2.Id == result.Item2.Id) ||
            (d.Item1.Id == result.Item2.Id && d.Item2.Id == result.Item1.Id));

        if (!yaExiste)
            _context.DeteccionResultados.Add(result);
        _context.SaveChanges();

    }

    public List<DeteccionResultado> GetAllDetects()
    {
        return _context.DeteccionResultados.ToList();
    }

    public bool SearchIdInDetections(int id)
    {
        return _context.DeteccionResultados.Any(d => d.Item1.Id == id || d.Item2.Id == id);
    }
    public void DeleteDetection(DeteccionResultado result)
    {
        _context.DeteccionResultados.Remove(result);
        _context.SaveChanges();

    }

    public void CleanDetect()
    {
        _context.DeteccionResultados.RemoveRange(_context.DeteccionResultados);
        _context.SaveChanges();

    }
}