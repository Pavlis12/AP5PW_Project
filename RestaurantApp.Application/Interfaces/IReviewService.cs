using RestaurantApp.Application.DTOs;

namespace RestaurantApp.Application.Interfaces
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetAllReviewsAsync();
        Task<ReviewDto?> GetReviewByIdAsync(int id);
        Task CreateReviewAsync(CreateReviewDto dto);
        Task UpdateReviewAsync(ReviewDto dto);
        Task DeleteReviewAsync(int id);
    }
}