using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using EnergyShop.Data;
using EnergyShop.ViewModels;

namespace EnergyShop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        using (var db = new ShopDbContext())
        {
            db.Database.EnsureCreated();
            EnsureEmailColumn(db);
            DbInitializer.Seed(db);
        }

        var window = new MainWindow { DataContext = new MainViewModel(new ShopDbContext()) };
        window.Show();
    }

    private static void EnsureEmailColumn(ShopDbContext db)
    {
        var connection = (SqliteConnection)db.Database.GetDbConnection();
        var wasOpen = connection.State == System.Data.ConnectionState.Open;
        if (!wasOpen) connection.Open();

        try
        {
            using var command = connection.CreateCommand();
            command.CommandText = "PRAGMA table_info('Orders');";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                if (reader.GetString(1) == "Email") return;
            }
            reader.Close();

            command.CommandText = "ALTER TABLE Orders ADD COLUMN Email TEXT NOT NULL DEFAULT '';";
            command.ExecuteNonQuery();
        }
        finally
        {
            if (!wasOpen) connection.Close();
        }
    }
}

