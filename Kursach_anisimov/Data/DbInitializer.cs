using EnergyShop.Models;

namespace EnergyShop.Data;

// Тестовый каталог
public static class DbInitializer
{
    public static void Seed(ShopDbContext db)
    {
        if (db.Products.Any()) return;
        db.Products.AddRange(
            new Product { Name = "Volt", Category = "Классический", Flavor = "Цитрус", VolumeMl = 500, Price = 129, StockQuantity = 24 },
            new Product { Name = "Red Bull", Category = "Классический", Flavor = "Оригинальный", VolumeMl = 250, Price = 149, StockQuantity = 18 },
            new Product { Name = "Adrenaline Rush", Category = "Классический", Flavor = "Оригинальный", VolumeMl = 449, Price = 139, StockQuantity = 30 },
            new Product { Name = "Burn", Category = "Фруктовый", Flavor = "Яблоко-киви", VolumeMl = 449, Price = 135, StockQuantity = 16 },
            new Product { Name = "Monster Energy", Category = "Классический", Flavor = "Mango Loco", VolumeMl = 500, Price = 179, StockQuantity = 12 },
            new Product { Name = "Gorilla", Category = "Без сахара", Flavor = "Лайм", VolumeMl = 450, Price = 119, StockQuantity = 20 });
        db.SaveChanges();
    }
}
