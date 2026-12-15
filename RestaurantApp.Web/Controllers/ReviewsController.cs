using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;
using RestaurantApp.Web.Models;

namespace RestaurantApp.Web.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var viewModel = await BuildViewModelAsync(new CreateReviewDto
            {
                ReviewerName = User.Identity?.Name ?? string.Empty
            });

            return View(viewModel);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReviewDto newReview)
        {
            if (!ModelState.IsValid)
            {
                var viewModel = await BuildViewModelAsync(newReview);
                return View("Index", viewModel);
            }

            await _reviewService.CreateReviewAsync(newReview);
            TempData["SuccessMessage"] = "Děkujeme za vaše hodnocení!";
            return RedirectToAction(nameof(Index));
        }

        private async Task<ReviewsPageViewModel> BuildViewModelAsync(CreateReviewDto newReview)
        {
            var reviews = (await _reviewService.GetAllReviewsAsync()).ToList();
            return new ReviewsPageViewModel
            {
                Reviews = reviews,
                AverageRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 1) : 0,
                NewReview = newReview
            };
        }
    }
}