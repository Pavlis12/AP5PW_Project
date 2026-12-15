using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;

namespace RestaurantApp.Web.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITableService _tableService;
        private readonly IMenuService _menuService;

        public ReservationsController(
            IReservationService reservationService,
            ITableService tableService,
            IMenuService menuService)
        {
            _reservationService = reservationService;
            _tableService = tableService;
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var reservations = await _reservationService.GetMyReservationsAsync();
            return View(reservations);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateTablesDropDownAsync();

            var menuItems = await _menuService.GetAllMenuItemsAsync();
            var now = DateTime.Now;
            var defaultTime = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0).AddHours(2);

            var model = new CreateReservationDto
            {
                CustomerEmail = User.Identity?.Name ?? string.Empty,
                ReservationTime = defaultTime,
                PreorderedMeals = menuItems
                    .Where(m => m.IsAvailable)
                    .Select(m => new PreorderMealItemDto
                    {
                        MenuItemId = m.Id,
                        MenuItemName = m.Title,
                        Price = m.Price,
                        Quantity = 0
                    })
                    .ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateReservationDto dto)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTablesDropDownAsync(dto.RestaurantTableId);
                return View(dto);
            }

            var (success, errorMessage) = await _reservationService.CreateReservationAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Rezervaci se nepodařilo vytvořit.");
                await PopulateTablesDropDownAsync(dto.RestaurantTableId);
                return View(dto);
            }

            TempData["SuccessMessage"] = "Rezervace byla úspěšně vytvořena.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelled = await _reservationService.CancelReservationAsync(id);
            if (cancelled)
            {
                TempData["SuccessMessage"] = "Rezervace byla zrušena.";
            }
            else
            {
                TempData["ErrorMessage"] = "Rezervaci se nepodařilo zrušit.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTablesDropDownAsync(int? selectedTableId = null)
        {
            var tables = await _tableService.GetAllTablesAsync();
            var tableItems = tables.Select(t => new
            {
                t.Id,
                DisplayText = string.IsNullOrWhiteSpace(t.Location)
                    ? $"Stůl č. {t.TableNumber} ({t.Seats} míst)"
                    : $"Stůl č. {t.TableNumber} ({t.Seats} míst – {t.Location})"
            });

            ViewBag.Tables = new SelectList(tableItems, "Id", "DisplayText", selectedTableId);
        }
    }
}