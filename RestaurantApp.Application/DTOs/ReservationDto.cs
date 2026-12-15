namespace RestaurantApp.Application.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public DateTime ReservationTime { get; set; }
        public int NumberOfPeople { get; set; }
        public string? Note { get; set; }
        public int TableNumber { get; set; }
        public string? TableLocation { get; set; }
        public List<string> PreorderedMeals { get; set; } = new();
    }
}