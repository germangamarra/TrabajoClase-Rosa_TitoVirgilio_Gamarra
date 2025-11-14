using Domain;
using Microsoft.EntityFrameworkCore;
namespace Repository
{
    public class ReservationRepository
    {
        private readonly SqlContext _context;

        public ReservationRepository(SqlContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            _context = context;
        }

        public void Add(Reserva reserva)
        {
            if (reserva == null)
            {
                throw new ArgumentNullException(nameof(reserva));
            }

            _context.Reservas.Add(reserva);
            _context.SaveChanges();
        }

        public Reserva? GetById(int id)
        {
            Reserva? reserva =
                _context.Reservas
                    .Include(r => r.Cluster)
                    .ThenInclude(c => c.ClusterItems)
                    .Include(r => r.Cluster)
                    .ThenInclude(c => c.CanonicalItem)
                    .FirstOrDefault(r => r.Id == id);

            return reserva;
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}