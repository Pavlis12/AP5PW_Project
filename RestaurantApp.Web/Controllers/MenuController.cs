using Microsoft.AspNetCore.Mvc;
using RestaurantApp.Application.Interfaces;
using RestaurantApp.Web.Models;

namespace RestaurantApp.Web.Controllers
{
    public class MenuController : Controller
    {
        private readonly IMenuService _menuService;

        public MenuController(IMenuService menuService)
        {
            _menuService = menuService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await _menuService.GetAllCategoriesAsync();
            var items = await _menuService.GetAllMenuItemsAsync();

            var viewModel = new MenuPageViewModel
            {
                Categories = categories,
                MenuItems = items.Where(i => i.IsAvailable)
            };

            return View(viewModel);
        }
    }
}