using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;
using RestaurantApp.Domain.Entities;
using RestaurantApp.Domain.Interfaces;

namespace RestaurantApp.Application.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IRepository<Reservation> _reservationRepository;
        private readonly IRepository<RestaurantTable> _tableRepository;
        private readonly IRepository<MenuItem> _menuItemRepository;
        private readonly IRepository<ReservationItem> _reservationItemRepository;
        private readonly ICurrentUserService _currentUserService;

        public ReservationService(
            IRepository<Reservation> reservationRepository,
            IRepository<RestaurantTable> tableRepository,
            IRepository<MenuItem> menuItemRepository,
            IRepository<ReservationItem> reservationItemRepository,
            ICurrentUserService currentUserService)
        {
            _reservationRepository = reservationRepository;
            _tableRepository = tableRepository;
            _menuItemRepository = menuItemRepository;
            _reservationItemRepository = reservationItemRepository;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<ReservationDto>> GetMyReservationsAsync()
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Enumerable.Empty<ReservationDto>();
            }

            var allReservations = await _reservationRepository.GetAllAsync();
            var myReservations = allReservations
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.ReservationTime);

            return await MapReservationsAsync(myReservations);
        }

        public async Task<IEnumerable<ReservationDto>> GetAllReservationsAsync()
        {
            var allReservations = await _reservationRepository.GetAllAsync();
            var sorted = allReservations.OrderByDescending(r => r.ReservationTime);

            return await MapReservationsAsync(sorted);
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

            var existingReservations = await _reservationRepository.GetAllAsync();
            var isOccupied = existingReservations.Any(r =>
                r.RestaurantTableId == dto.RestaurantTableId &&
                Math.Abs((r.ReservationTime - dto.ReservationTime).TotalHours) < 2);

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

            var existingReservations = await _reservationRepository.GetAllAsync();
            var isOccupied = existingReservations.Any(r =>
                r.Id != dto.Id &&
                r.RestaurantTableId == dto.RestaurantTableId &&
                Math.Abs((r.ReservationTime - dto.ReservationTime).TotalHours) < 2);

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

        private async Task<IEnumerable<ReservationDto>> MapReservationsAsync(IEnumerable<Reservation> reservations)
        {
            var tables = (await _tableRepository.GetAllAsync()).ToDictionary(t => t.Id);
            var menuItems = (await _menuItemRepository.GetAllAsync()).ToDictionary(m => m.Id);
            var allItems = await _reservationItemRepository.GetAllAsync();

            return reservations.Select(r =>
            {
                tables.TryGetValue(r.RestaurantTableId, out var table);
                var meals = allItems
                    .Where(i => i.ReservationId == r.Id)
                    .Select(i =>
                    {
                        var mealName = menuItems.TryGetValue(i.MenuItemId, out var m) ? m.Title : "Neznámé jídlo";
                        return $"{i.Quantity}× {mealName}";
                    })
                    .ToList();

                return new ReservationDto
                {
                    Id = r.Id,
                    CustomerName = r.CustomerName,
                    CustomerEmail = r.CustomerEmail,
                    CustomerPhone = r.CustomerPhone,
                    ReservationTime = r.ReservationTime,
                    NumberOfPeople = r.NumberOfPeople,
                    Note = r.Note,
                    TableNumber = table?.TableNumber ?? 0,
                    TableLocation = table?.Location,
                    PreorderedMeals = meals
                };
            }).ToList();
        }
    }
}