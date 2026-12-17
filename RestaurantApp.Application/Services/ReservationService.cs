using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;

namespace RestaurantApp.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly IRestaurantTableRepository _tableRepository;
        private readonly ICurrentUserService _currentUserService;

        public ReservationService(
            IReservationRepository reservationRepository,
            IRestaurantTableRepository tableRepository,
            ICurrentUserService currentUserService)
        {
            _reservationRepository = reservationRepository;
            _tableRepository = tableRepository;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<ReservationDto>> GetMyReservationsAsync()
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Enumerable.Empty<ReservationDto>();
            }

            var myReservations = await _reservationRepository.GetByUserIdWithDetailsAsync(userId);
            return MapReservations(myReservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetAllReservationsAsync()
        {
            var sorted = await _reservationRepository.GetAllWithDetailsAsync();
            return MapReservations(sorted);
        }

        public async Task<UpdateReservationDto?> GetReservationForEditAsync(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation == null) return null;

            return new UpdateReservationDto
            {
                Id = reservation.Id,
                CustomerName = reservation.CustomerName,
                CustomerEmail = reservation.CustomerEmail,
                CustomerPhone = reservation.CustomerPhone,
                ReservationTime = reservation.ReservationTime,
                NumberOfPeople = reservation.NumberOfPeople,
                RestaurantTableId = reservation.RestaurantTableId,
                Note = reservation.Note
            };
        }

        public async Task<(bool Success, string? ErrorMessage)> CreateReservationAsync(CreateReservationDto dto)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return (false, "Pro vytvoření rezervace musíte být přihlášeni.");
            }

            if (dto.ReservationTime <= DateTime.Now)
            {
                return (false, "Rezervaci nelze vytvořit v minulosti.");
            }

            var table = await _tableRepository.GetByIdAsync(dto.RestaurantTableId);
            if (table == null)
            {
                return (false, "Vybraný stůl neexistuje.");
            }

            if (dto.NumberOfPeople > table.Seats)
            {
                return (false, $"Vybraný stůl č. {table.TableNumber} má kapacitu pouze {table.Seats} míst.");
            }

            var isOccupied = await _reservationRepository.IsTableOccupiedAsync(
                dto.RestaurantTableId,
                dto.ReservationTime);

            if (isOccupied)
            {
                return (false, $"Stůl č. {table.TableNumber} je v tomto čase již obsazený (rezervace trvá 2 hodiny).");
            }

            var reservation = new Reservation
            {
                UserId = userId,
                CustomerName = dto.CustomerName,
                CustomerEmail = dto.CustomerEmail,
                CustomerPhone = dto.CustomerPhone,
                ReservationTime = dto.ReservationTime,
                NumberOfPeople = dto.NumberOfPeople,
                RestaurantTableId = dto.RestaurantTableId,
                Note = dto.Note,
                PreorderedMeals = dto.PreorderedMeals
                    .Where(m => m.Quantity > 0)
                    .Select(m => new ReservationItem
                    {
                        MenuItemId = m.MenuItemId,
                        Quantity = m.Quantity
                    })
                    .ToList()
            };

            await _reservationRepository.AddAsync(reservation);
            await _reservationRepository.SaveChangesAsync();

            return (true, null);
        }

        public async Task<(bool Success, string? ErrorMessage)> UpdateReservationAsync(UpdateReservationDto dto)
        {
            var reservation = await _reservationRepository.GetByIdAsync(dto.Id);
            if (reservation == null)
            {
                return (false, "Rezervace nebyla nalezena.");
            }

            var table = await _tableRepository.GetByIdAsync(dto.RestaurantTableId);
            if (table == null)
            {
                return (false, "Vybraný stůl neexistuje.");
            }

            if (dto.NumberOfPeople > table.Seats)
            {
                return (false, $"Vybraný stůl č. {table.TableNumber} má kapacitu pouze {table.Seats} míst.");
            }

            var isOccupied = await _reservationRepository.IsTableOccupiedAsync(
                dto.RestaurantTableId,
                dto.ReservationTime,
                excludeReservationId: dto.Id);

            if (isOccupied)
            {
                return (false, $"Stůl č. {table.TableNumber} je v tomto čase již obsazený jinou rezervací.");
            }

            reservation.CustomerName = dto.CustomerName;
            reservation.CustomerEmail = dto.CustomerEmail;
            reservation.CustomerPhone = dto.CustomerPhone;
            reservation.ReservationTime = dto.ReservationTime;
            reservation.NumberOfPeople = dto.NumberOfPeople;
            reservation.RestaurantTableId = dto.RestaurantTableId;
            reservation.Note = dto.Note;

            _reservationRepository.Update(reservation);
            await _reservationRepository.SaveChangesAsync();

            return (true, null);
        }

        public async Task<bool> CancelReservationAsync(int reservationId)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return false;
            }

            var reservation = await _reservationRepository.GetByIdAsync(reservationId);
            if (reservation == null || reservation.UserId != userId)
            {
                return false;
            }

            _reservationRepository.Delete(reservation);
            await _reservationRepository.SaveChangesAsync();
            return true;
        }

        public async Task DeleteReservationAsync(int id)
        {
            var reservation = await _reservationRepository.GetByIdAsync(id);
            if (reservation != null)
            {
                _reservationRepository.Delete(reservation);
                await _reservationRepository.SaveChangesAsync();
            }
        }

        private IEnumerable<ReservationDto> MapReservations(IEnumerable<Reservation> reservations)
        {
            return reservations.Select(r => new ReservationDto
            {
                Id = r.Id,
                CustomerName = r.CustomerName,
                CustomerEmail = r.CustomerEmail,
                CustomerPhone = r.CustomerPhone,
                ReservationTime = r.ReservationTime,
                NumberOfPeople = r.NumberOfPeople,
                Note = r.Note,
                TableNumber = r.RestaurantTable?.TableNumber ?? 0,
                TableLocation = r.RestaurantTable?.Location,
                PreorderedMeals = r.PreorderedMeals
                    .Select(i => $"{i.Quantity}× {i.MenuItem?.Title ?? "Neznámé jídlo"}")
                    .ToList()
            }).ToList();
        }
    }
}