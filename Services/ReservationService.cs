using Domain;
using Repository;

namespace Services
{
    public class ReservationService
    {
        private readonly ReservationRepository _reservationRepository;
        private readonly CatalogRepository _catalogRepository;

        public ReservationService(ReservationRepository reservationRepository, CatalogRepository catalogRepository)
        {
            if (reservationRepository == null)
            {
                throw new ArgumentNullException(nameof(reservationRepository));
            }

            _reservationRepository = reservationRepository;
            _catalogRepository = catalogRepository;
        }
        
        public Cluster GetClusterByCanonicalItemTitle(string title)
        {
            return _catalogRepository.FindClusterByCanonicalItemTitle(title);
        }
        
        public void CreateReservation(string canonItem, int quantityToReserve)
        {
            Cluster cluster = GetClusterByCanonicalItemTitle(canonItem);
            ValidateClusterNotNull(cluster);

            Reservation reservation = Reservation.Create(cluster, quantityToReserve);
            _catalogRepository.SaveChanges();
            _reservationRepository.Add(reservation);

        }

        private void ValidateClusterNotNull(Cluster cluster)
        {
            if (cluster == null)
            {
                throw new ArgumentNullException(nameof(cluster), "Cluster is required to create a reservation.");
            }
        }
    }
}