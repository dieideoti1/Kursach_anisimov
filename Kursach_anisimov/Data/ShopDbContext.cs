using EnergyShop.Models;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace EnergyShop.Data;

public class ShopDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ShopOrder> Orders => Set<ShopOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EnergyShop");
        Directory.CreateDirectory(folder);
        options.UseSqlite($"Data Source={Path.Combine(folder, "energyshop.db")}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().ToTable(table => table.HasCheckConstraint("CK_Product_Price", "Price >= 0"));
        modelBuilder.Entity<Product>().ToTable(table => table.HasCheckConstraint("CK_Product_Stock", "StockQuantity >= 0"));
        modelBuilder.Entity<Product>().ToTable(table => table.HasCheckConstraint("CK_Product_Volume", "VolumeMl > 0"));
        modelBuilder.Entity<Product>().Property(p => p.Price).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrder>().Property(o => o.Total).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrder>().Property(o => o.Email).HasMaxLength(254).IsRequired();
        modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(10, 2);
        modelBuilder.Entity<ShopOrder>().HasMany(o => o.Items).WithOne().HasForeignKey(i => i.ShopOrderId);
        modelBuilder.Entity<OrderItem>().ToTable(table => table.HasCheckConstraint("CK_OrderItem_Quantity", "Quantity > 0"));
        modelBuilder.Entity<OrderItem>().ToTable(table => table.HasCheckConstraint("CK_OrderItem_UnitPrice", "UnitPrice >= 0"));
    }
}
