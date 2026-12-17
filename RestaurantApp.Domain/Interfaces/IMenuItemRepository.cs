using RestaurantApp.Domain.Entities;

namespace RestaurantApp.Domain.Interfaces
{
    public interface IMenuItemRepository : IRepository<MenuItem>
    {
        Task<IEnumerable<MenuItem>> GetAllWithCategoryAsync();
    }
}