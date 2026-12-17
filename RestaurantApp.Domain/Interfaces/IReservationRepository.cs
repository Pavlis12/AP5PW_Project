using RestaurantApp.Domain.Entities;

namespace RestaurantApp.Domain.Interfaces
{
    public interface IReservationRepository : IRepository<Reservation>
    {
        Task<IEnumerable<Reservation>> GetByUserIdWithDetailsAsync(string userId);
        Task<IEnumerable<Reservation>> GetAllWithDetailsAsync();
        Task<bool> IsTableOccupiedAsync(int tableId, DateTime reservationTime, int? excludeReservationId = null);
    }
}