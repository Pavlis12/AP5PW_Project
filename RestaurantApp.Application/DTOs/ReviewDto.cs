using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Application.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Jméno recenzenta je povinné.")]
        [StringLength(100, ErrorMessage = "Jméno může mít maximálně 100 znaků.")]
        public string ReviewerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vyberte hodnocení.")]
        [Range(1, 5, ErrorMessage = "Hodnocení musí být od 1 do 5 hvězdiček.")]
        public int Rating { get; set; }

        [StringLength(1000, ErrorMessage = "Komentář může mít maximálně 1000 znaků.")]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}