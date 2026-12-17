using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;
using RestaurantApp.Infrastructure.Data;

namespace RestaurantApp.Infrastructure.Repositories
{
    public class ReservationRepository : Repository<Reservation>, IReservationRepository
    {
        public ReservationRepository(RestaurantDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Reservation>> GetByUserIdWithDetailsAsync(string userId)
        {
            return await _context.Reservations
                .AsNoTracking()
                .Include(r => r.RestaurantTable)
                .Include(r => r.PreorderedMeals)
                    .ThenInclude(m => m.MenuItem)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Reservation>> GetAllWithDetailsAsync()
        {
            return await _context.Reservations
                .AsNoTracking()
                .Include(r => r.RestaurantTable)
                .Include(r => r.PreorderedMeals)
                    .ThenInclude(m => m.MenuItem)
                .OrderByDescending(r => r.ReservationTime)
                .ToListAsync();
        }

        public async Task<bool> IsTableOccupiedAsync(int tableId, DateTime reservationTime, int? excludeReservationId = null)
        {
            var from = reservationTime.AddHours(-2);
            var to = reservationTime.AddHours(2);

            return await _context.Reservations.AnyAsync(r =>
                r.RestaurantTableId == tableId &&
                (excludeReservationId == null || r.Id != excludeReservationId) &&
                r.ReservationTime > from &&
                r.ReservationTime < to);
        }
    }
}