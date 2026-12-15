using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantApp.Application.DTOs;
using RestaurantApp.Application.Interfaces;

namespace RestaurantApp.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReservationsController : Controller
    {
        private readonly IReservationService _reservationService;
        private readonly ITableService _tableService;

        public ReservationsController(
            IReservationService reservationService,
            ITableService tableService)
        {
            _reservationService = reservationService;
            _tableService = tableService;
        }

        public async Task<IActionResult> Index()
        {
            var reservations = await _reservationService.GetAllReservationsAsync();
            return View(reservations);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dto = await _reservationService.GetReservationForEditAsync(id);
            if (dto == null)
            {
                return NotFound();
            }

            await PopulateTablesDropDownAsync(dto.RestaurantTableId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateReservationDto dto)
        {
            if (id != dto.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await PopulateTablesDropDownAsync(dto.RestaurantTableId);
                return View(dto);
            }

            var (success, errorMessage) = await _reservationService.UpdateReservationAsync(dto);
            if (!success)
            {
                ModelState.AddModelError(string.Empty, errorMessage ?? "Rezervaci se nepodařilo upravit.");
                await PopulateTablesDropDownAsync(dto.RestaurantTableId);
                return View(dto);
            }

            TempData["SuccessMessage"] = "Rezervace byla úspěšně upravena.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _reservationService.DeleteReservationAsync(id);
            TempData["SuccessMessage"] = "Rezervace byla smazána.";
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