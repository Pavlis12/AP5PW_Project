using RestaurantApp.Application.DTOs;

namespace RestaurantApp.Web.Models
{
    public class ReviewsPageViewModel
    {
        public IEnumerable<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
        public double AverageRating { get; set; }
        public CreateReviewDto NewReview { get; set; } = new();
    }
}