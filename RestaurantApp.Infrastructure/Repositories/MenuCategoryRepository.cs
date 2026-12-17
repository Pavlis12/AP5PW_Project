using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;
using RestaurantApp.Infrastructure.Data;

namespace RestaurantApp.Infrastructure.Repositories
{
    public class MenuCategoryRepository : Repository<MenuCategory>, IMenuCategoryRepository
    {
        public MenuCategoryRepository(RestaurantDbContext context) : base(context)
        {
        }
    }
}