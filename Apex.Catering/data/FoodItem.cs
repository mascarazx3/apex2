using System.ComponentModel.DataAnnotations;

namespace Apex.Catering.data
{
    public class FoodItem
    {
        public int FoodItemId { get; set; }
        [MaxLength(50)]
        public required string Description { get; set; }
        public float UnitPrice { get; set; }
        public List<MenuFoodItem> Items { get; set; }

    }

}
