using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Application.DTOs
{
    public class CreateReviewDto
    {
        [Required(ErrorMessage = "Zadejte své jméno nebo přezdívku.")]
        [StringLength(100, ErrorMessage = "Jméno může mít maximálně 100 znaků.")]
        public string ReviewerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vyberte hodnocení.")]
        [Range(1, 5, ErrorMessage = "Hodnocení musí být od 1 do 5 hvězdiček.")]
        public int Rating { get; set; } = 5;

        [StringLength(1000, ErrorMessage = "Komentář může mít maximálně 1000 znaků.")]
        public string? Comment { get; set; }
    }
}