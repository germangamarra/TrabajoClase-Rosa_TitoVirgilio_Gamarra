using Domain;
using Microsoft.EntityFrameworkCore;

namespace Repository;

public class DeteccionRepository
{
    private readonly SqlContext _context;

    public DeteccionRepository(SqlContext context) => _context = context;



    public void SaveDetection(DeteccionResultado result)
    {
        if (result == null) throw new ArgumentNullException(nameof(result));

        // Asegurar FKs si vienen con entidades pobladas
        if (result.Item1 != null && result.Item1Id == 0) result.Item1Id = result.Item1.Id;
        if (result.Item2 != null && result.Item2Id == 0) result.Item2Id = result.Item2.Id;
        if (result.Catalogo != null && result.CatalogoId == 0) result.CatalogoId = result.Catalogo.Id;

        // Comprobar existencia usando FKs (considerar orden inverso)
        bool yaExiste = _context.DeteccionResultados.Any(d =>
            (d.Item1Id == result.Item1Id && d.Item2Id == result.Item2Id) ||
            (d.Item1Id == result.Item2Id && d.Item2Id == result.Item1Id));

        if (!yaExiste)
        {
            // Evitar insertar entidades relacionadas por accidente
            result.Item1 = null;
            result.Item2 = null;
            result.Catalogo = null;

            _context.DeteccionResultados.Add(result);
            _context.SaveChanges();
        }
    }

    public List<DeteccionResultado> GetAllDetects()
    {
        return _context.DeteccionResultados
            .Include(d => d.Item1)
            .Include(d => d.Item2)
            .Include(d => d.Catalogo)
            .ToList();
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
        if (_context.Database.IsInMemory())
        {
            var detects = _context.DeteccionResultados.ToList();
            if (detects.Count > 0)
            {
                _context.DeteccionResultados.RemoveRange(detects);
                _context.SaveChanges();
            }
            return;
        }

        var strategy = _context.Database.CreateExecutionStrategy();

        strategy.Execute(() =>
        {
            var all = _context.DeteccionResultados.ToList();
            if (all.Count > 0)
            {
                _context.DeteccionResultados.RemoveRange(all);
                _context.SaveChanges();
            }
        });
        

}


}