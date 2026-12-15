using RestaurantApp.Application.DTOs;

namespace RestaurantApp.Application.Interfaces
{
    public interface IReservationService
    {
        Task<IEnumerable<ReservationDto>> GetMyReservationsAsync();
        Task<IEnumerable<ReservationDto>> GetAllReservationsAsync();
        Task<UpdateReservationDto?> GetReservationForEditAsync(int id);
        Task<(bool Success, string? ErrorMessage)> CreateReservationAsync(CreateReservationDto dto);
        Task<(bool Success, string? ErrorMessage)> UpdateReservationAsync(UpdateReservationDto dto);
        Task<bool> CancelReservationAsync(int reservationId);
        Task DeleteReservationAsync(int id);
    }
}