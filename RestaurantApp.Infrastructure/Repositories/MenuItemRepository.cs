using Microsoft.EntityFrameworkCore;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;
using RestaurantApp.Infrastructure.Data;

namespace RestaurantApp.Infrastructure.Repositories
{
    public class MenuItemRepository : Repository<MenuItem>, IMenuItemRepository
    {
        public MenuItemRepository(RestaurantDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<MenuItem>> GetAllWithCategoryAsync()
        {
            return await _context.MenuItems
                .AsNoTracking()
                .Include(m => m.MenuCategory)
                .ToListAsync();
        }
    }
}