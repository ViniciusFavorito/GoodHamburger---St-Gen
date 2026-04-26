using GoodHamburger.API.Models;
using GoodHamburger.API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(e =>
        {
            e.Property(o => o.Subtotal).HasColumnType("decimal(18,2)");
            e.Property(o => o.DiscountPercent).HasColumnType("decimal(5,2)");
            e.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)");
            e.Property(o => o.Total).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<MenuItem>(e =>
        {
            e.Property(m => m.Price).HasColumnType("decimal(18,2)");
            e.HasData(
                new MenuItem { Id = 1, Name = "X Burger",    Price = 5.00m, Type = MenuItemType.Sandwich },
                new MenuItem { Id = 2, Name = "X Egg",       Price = 4.50m, Type = MenuItemType.Sandwich },
                new MenuItem { Id = 3, Name = "X Bacon",     Price = 7.00m, Type = MenuItemType.Sandwich },
                new MenuItem { Id = 4, Name = "Batata frita",Price = 2.00m, Type = MenuItemType.Fries    },
                new MenuItem { Id = 5, Name = "Refrigerante",Price = 2.50m, Type = MenuItemType.Soda     }
            );
        });
    }
}
