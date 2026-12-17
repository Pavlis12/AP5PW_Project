using RestaurantApp.Domain.Entities;

namespace RestaurantApp.Domain.Interfaces
{
    public interface IReviewRepository : IRepository<Review>
    {
        Task<IEnumerable<Review>> GetAllOrderedByDateAsync();
    }
}