using System.ComponentModel.DataAnnotations;

namespace RestaurantApp.Application.DTOs
{
    public class UpdateReservationDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Jméno zákazníka je povinné.")]
        [StringLength(100, ErrorMessage = "Jméno může mít maximálně 100 znaků.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-mail je povinný.")]
        [EmailAddress(ErrorMessage = "Zadejte platný e-mail.")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Neplatné telefonní číslo.")]
        public string? CustomerPhone { get; set; }

        [Required(ErrorMessage = "Vyberte datum a čas rezervace.")]
        public DateTime ReservationTime { get; set; }

        [Required(ErrorMessage = "Zadejte počet osob.")]
        [Range(1, 20, ErrorMessage = "Počet osob musí být mezi 1 a 20.")]
        public int NumberOfPeople { get; set; }

        [Required(ErrorMessage = "Vyberte stůl.")]
        public int RestaurantTableId { get; set; }

        [StringLength(500, ErrorMessage = "Poznámka může mít maximálně 500 znaků.")]
        public string? Note { get; set; }
    }
}