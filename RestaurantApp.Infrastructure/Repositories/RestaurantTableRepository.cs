using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;
using RestaurantApp.Infrastructure.Data;

namespace RestaurantApp.Infrastructure.Repositories
{
    public class RestaurantTableRepository : Repository<RestaurantTable>, IRestaurantTableRepository
    {
        public RestaurantTableRepository(RestaurantDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<RestaurantTable>> GetAllOrderedAsync()
        {
            return await _context.RestaurantTables
                .AsNoTracking()
                .OrderBy(t => t.TableNumber)
                .ToListAsync();
        }
    }
}