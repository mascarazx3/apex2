using Microsoft.EntityFrameworkCore;

namespace Apex.Catering.data
{
    public class MenuDbContext : DbContext
    {
        public DbSet<MenuFoodItem> MenuFoodItem { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<FoodItem> Fooditem { get; set; }
        public DbSet<FoodBooking> FoodBookings { get; set; }
        private string DbPAth { get; set; } = string.Empty;

        public MenuDbContext()
        {
            var folder = Environment.SpecialFolder.MyDocuments;
            var path = Environment.GetFolderPath(folder);
            DbPAth = Path.Join(path, "apex.menu.db");
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlite($"Data Source={DbPAth}");
        }
        protected override void OnModelCreating(ModelBuilder Builder)
        {
            base.OnModelCreating(Builder);

            Builder.Entity<MenuFoodItem>()
            .HasKey(ts => new { ts.MenuId, ts.FoodItemId });

            Builder.Entity<FoodItem>()
            .HasMany(c => c.Items)
            .WithOne(tr => tr.FoodItem)
            .HasForeignKey(tr => tr.FoodItemId)
            .OnDelete(DeleteBehavior.Restrict);

            Builder.Entity<Menu>()
             .HasMany(c => c.FoodBookings)
             .WithOne(tr => tr.Menu)
             .OnDelete(DeleteBehavior.Restrict);

            Builder.Entity<FoodItem>().HasData(
               new FoodItem { FoodItemId = 001, Description = "Red Apple" },
               new FoodItem { FoodItemId = 002, Description = "Burgers And Fries" },
               new FoodItem { FoodItemId = 003, Description = "Pepperoni Pizza" }
               );
        }
    }
}
