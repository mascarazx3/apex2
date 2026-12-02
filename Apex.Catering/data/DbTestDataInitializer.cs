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
                new Menu { MenuId = 001, MenuName = "Applebees"},
                new Menu { MenuId = 002, MenuName = "Red Lobster"},
                new Menu { MenuId = 003, MenuName = "InNOut"},
            };
            _context.AddRange(menuList);
            _context.SaveChanges();

            var foodbookingList = new List<FoodBooking>() {
                new FoodBooking { FoodBookingID = 001, ClientReferenceID = 001, NumberOfGuests = 5, MenuID = 1},
                new FoodBooking { FoodBookingID = 002, ClientReferenceID = 001, NumberOfGuests = 6, MenuID = 2},
                new FoodBooking { FoodBookingID = 003, ClientReferenceID = 001, NumberOfGuests = 7, MenuID = 3},
            };
            _context.AddRange(foodbookingList);
            _context.SaveChanges();
        }
    }
}
