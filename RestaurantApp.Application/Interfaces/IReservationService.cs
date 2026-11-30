using RestaurantApp.Application.DTOs;

namespace RestaurantApp.Application.Interfaces
{
    public interface IReservationService
    {
        Task<IEnumerable<ReservationDto>> GetMyReservationsAsync();
        Task<(bool Success, string? ErrorMessage)> CreateReservationAsync(CreateReservationDto dto);
        Task<bool> CancelReservationAsync(int reservationId);
    }
}