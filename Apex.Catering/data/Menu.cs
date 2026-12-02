using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.data
{
    public class Menu
    {
        public int MenuId { get; set; }

        [MaxLength(50)]
        public required string MenuName { get; set; }
        public List<FoodBooking>? FoodBookings { get; set; }
        public List<MenuFoodItem>? FoodItems { get; set; }
    }
}
