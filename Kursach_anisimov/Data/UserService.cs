using System.Security.Cryptography;
using EnergyShop.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EnergyShop.Data;

// Вход и регистрация
public class UserService(ShopDbContext db)
{
    public string? Register(string name, string email, string password)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var salt = RandomNumberGenerator.GetBytes(16);
        var user = new ShopUser
        {
            Name = name.Trim(),
            Email = normalizedEmail,
            PasswordSalt = Convert.ToBase64String(salt),
            PasswordHash = HashPassword(password, salt)
        };
        try
        {
            db.Users.Add(user);
            db.SaveChanges();
            return null;
        }
        catch (DbUpdateException exception) when (IsEmailConflict(exception))
        {
            db.Entry(user).State = EntityState.Detached;
            return "Пользователь с такой почтой уже зарегистрирован.";
        }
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

        try
        {
            var salt = Convert.FromBase64String(user.PasswordSalt);
            var enteredHash = Convert.FromBase64String(HashPassword(password, salt));
            var savedHash = Convert.FromBase64String(user.PasswordHash);
            return CryptographicOperations.FixedTimeEquals(enteredHash, savedHash) ? user : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static string HashPassword(string password, byte[] salt)
    {
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(hash);
    }

    private static bool IsEmailConflict(DbUpdateException exception) =>
        exception.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 };
}
