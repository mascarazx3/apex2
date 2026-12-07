using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.data
{
    public class DbTestDataInitializer
    {
        private readonly MenuDbContext _context;
        public DbTestDataInitializer(MenuDbContext context)
        {
            _context = context;
        }
        public void Initialize()
        {
            if (_context.Menu.Any())
            {
                return;
            }
            var menuList = new List<Menu>(){
                new Menu { MenuId = 1, MenuName = "Applebees"},
                new Menu { MenuId = 2, MenuName = "Red Lobster"},
                new Menu { MenuId = 3, MenuName = "InNOut"},
                new Menu { MenuId = 4, MenuName = "Olive Garden"},
                new Menu { MenuId = 5, MenuName = "Arbys"},
                new Menu { MenuId = 6, MenuName = "Papa John's Pizza"}
            };
            _context.AddRange(menuList);
            _context.SaveChanges();

            var foodbookingList = new List<FoodBooking>() {
                new FoodBooking { FoodBookingID = 1, ClientReferenceID = 1, NumberOfGuests = 5, MenuID = 1},
                new FoodBooking { FoodBookingID = 2, ClientReferenceID = 1, NumberOfGuests = 6, MenuID = 2},
                new FoodBooking { FoodBookingID = 3, ClientReferenceID = 1, NumberOfGuests = 7, MenuID = 3},
                new FoodBooking { FoodBookingID = 4, ClientReferenceID = 1, NumberOfGuests = 5, MenuID = 4},
                new FoodBooking { FoodBookingID = 5, ClientReferenceID = 1, NumberOfGuests = 6, MenuID = 5},
                new FoodBooking { FoodBookingID = 6, ClientReferenceID = 1, NumberOfGuests = 7, MenuID = 6}
            };
            _context.AddRange(foodbookingList);
            _context.SaveChanges();
        }
    }
}
