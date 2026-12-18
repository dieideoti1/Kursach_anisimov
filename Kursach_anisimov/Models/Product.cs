namespace EnergyShop.Models;

// Товар каталога
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Flavor { get; set; } = "";
    public int VolumeMl { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public string ImagePath { get; set; } = "";
    public bool HasImage => !string.IsNullOrWhiteSpace(ImagePath);
}
