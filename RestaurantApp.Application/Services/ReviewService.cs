using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;

namespace RestaurantApp.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IRepository<Review> _reviewRepository;

        public ReviewService(IRepository<Review> reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<IEnumerable<ReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepository.GetAllAsync();
            return reviews
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                });
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review == null) return null;

            return new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };
        }

        public async Task CreateReviewAsync(CreateReviewDto dto)
        {
            var review = new Review
            {
                ReviewerName = dto.ReviewerName,
                Rating = dto.Rating,
                Comment = dto.Comment,
                CreatedAt = DateTime.Now
            };

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();
        }

        public async Task UpdateReviewAsync(ReviewDto dto)
        {
            var review = await _reviewRepository.GetByIdAsync(dto.Id);
            if (review != null)
            {
                review.ReviewerName = dto.ReviewerName;
                review.Rating = dto.Rating;
                review.Comment = dto.Comment;

                _reviewRepository.Update(review);
                await _reviewRepository.SaveChangesAsync();
            }
        }

        public async Task DeleteReviewAsync(int id)
        {
            var review = await _reviewRepository.GetByIdAsync(id);
            if (review != null)
            {
                _reviewRepository.Delete(review);
                await _reviewRepository.SaveChangesAsync();
            }
        }
    }
}