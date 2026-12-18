namespace EnergyShop.Models;

// Пользователь магазина
public class ShopUser
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public string Phone { get; set; } = "";
}
