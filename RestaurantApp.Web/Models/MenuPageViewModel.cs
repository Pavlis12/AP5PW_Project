using RestaurantApp.Domain.Entities;

namespace RestaurantApp.Web.Models
{
    public class MenuPageViewModel
    {
        public IEnumerable<MenuCategory> Categories { get; set; } = new List<MenuCategory>();
        public IEnumerable<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}