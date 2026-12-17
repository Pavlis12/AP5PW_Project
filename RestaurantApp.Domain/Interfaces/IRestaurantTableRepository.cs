using RestaurantApp.Domain.Entities;

namespace RestaurantApp.Domain.Interfaces
{
    public interface IRestaurantTableRepository : IRepository<RestaurantTable>
    {
        Task<IEnumerable<RestaurantTable>> GetAllOrderedAsync();
    }
}