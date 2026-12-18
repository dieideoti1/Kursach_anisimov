using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using EnergyShop.Data;
using EnergyShop.ViewModels;

namespace EnergyShop;

// Запуск приложения
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;
        using (var db = new ShopDbContext())
        {
            db.Database.EnsureCreated();
            EnsureColumn(db, "Orders", "Email");
            EnsureColumn(db, "Products", "ImagePath");
            EnsureColumn(db, "Orders", "UserId", "INTEGER");
            db.Database.ExecuteSqlRaw("CREATE TABLE IF NOT EXISTS Users (Id INTEGER NOT NULL CONSTRAINT PK_Users PRIMARY KEY AUTOINCREMENT, Name TEXT NOT NULL, Email TEXT NOT NULL, PasswordHash TEXT NOT NULL, PasswordSalt TEXT NOT NULL, Phone TEXT NOT NULL DEFAULT '');");
            db.Database.ExecuteSqlRaw("CREATE UNIQUE INDEX IF NOT EXISTS IX_Users_Email ON Users (Email);");
            DbInitializer.Seed(db);
        }

        var loginWindow = new LoginWindow(new UserService(new ShopDbContext()));
        if (loginWindow.ShowDialog() != true || loginWindow.CurrentUser is null)
        {
            Shutdown();
            return;
        }

        var window = new MainWindow
        {
            DataContext = new MainViewModel(new ShopDbContext(), loginWindow.CurrentUser)
        };
        MainWindow = window;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        window.Show();
    }

    private static void EnsureColumn(ShopDbContext db, string tableName, string columnName, string type = "TEXT")
    {
        var connection = (SqliteConnection)db.Database.GetDbConnection();
        var wasClosed = connection.State != System.Data.ConnectionState.Open;
        if (wasClosed) connection.Open();

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = $"PRAGMA table_info('{tableName}');";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                if (reader.GetString(1) == columnName) return;
            }
            reader.Close();

            var defaultValue = type == "TEXT" ? " DEFAULT ''" : "";
            command.CommandText = $"ALTER TABLE {tableName} ADD COLUMN {columnName} {type}{defaultValue};";
            command.ExecuteNonQuery();
        }
        finally
        {
            if (wasClosed) connection.Close();
        }
    }
}

