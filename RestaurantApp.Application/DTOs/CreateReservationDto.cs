using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Application.DTOs
{
    public class CreateReservationDto
    {
        [Required(ErrorMessage = "Jméno je povinné.")]
        [StringLength(100, ErrorMessage = "Jméno může mít maximálně 100 znaků.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail je povinný.")]
        [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Neplatné telefonní číslo.")]
        public string? CustomerPhone { get; set; }

        [Required(ErrorMessage = "Vyberte datum a čas rezervace.")]
        public DateTime ReservationTime { get; set; } = DateTime.Now.AddHours(1);

        [Required(ErrorMessage = "Zadejte počet osob.")]
        [Range(1, 20, ErrorMessage = "Počet osob musí být mezi 1 a 20.")]
        public int NumberOfPeople { get; set; } = 2;

        [Required(ErrorMessage = "Vyberte stůl.")]
        public int RestaurantTableId { get; set; }

        [StringLength(500, ErrorMessage = "Poznámka může mít maximálně 500 znaků.")]
        public string? Note { get; set; }

        public List<PreorderMealItemDto> PreorderedMeals { get; set; } = new();
    }

    public class PreorderMealItemDto
    {
        public int MenuItemId { get; set; }
        public string MenuItemName { get; set; } = string.Empty;
        public decimal Price { get; set; }

        [Range(0, 50, ErrorMessage = "Množství musí být mezi 0 a 50.")]
        public int Quantity { get; set; }
    }
}