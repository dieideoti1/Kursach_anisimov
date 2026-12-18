using System.Security.Cryptography;
using EnergyShop.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyShop.Data;

// Вход и регистрация
public class UserService(ShopDbContext db)
{
    public string? Register(string name, string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        if (db.Users.Any(user => user.Email == normalizedEmail))
            return "Пользователь с такой почтой уже зарегистрирован.";

        var salt = RandomNumberGenerator.GetBytes(16);
        var user = new ShopUser
        {
            Name = name.Trim(),
            Email = normalizedEmail,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = HashPassword(password, salt)
        };
        db.Users.Add(user);
        db.SaveChanges();
        return null;
    }

    public void SavePhone(int userId, string phone)
    {
        var user = db.Users.Single(item => item.Id == userId);
        user.Phone = phone.Trim();
        db.SaveChanges();
    }

    public ShopUser? Login(string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = db.Users.SingleOrDefault(item => item.Email == normalizedEmail);
        if (user is null) return null;

        var salt = Convert.FromBase64String(user.PasswordSalt);
        var enteredHash = Convert.FromBase64String(HashPassword(password, salt));
        var savedHash = Convert.FromBase64String(user.PasswordHash);
        return CryptographicOperations.FixedTimeEquals(enteredHash, savedHash) ? user : null;
    }

    private static string HashPassword(string password, byte[] salt)
    {
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }
}
