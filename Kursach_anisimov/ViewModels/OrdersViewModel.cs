using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using EnergyShop.Data;
using EnergyShop.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyShop.ViewModels;

// История заказов
public class OrdersViewModel : INotifyPropertyChanged
{
    private readonly ShopDbContext _db;
    private readonly int _userId;
    private ShopOrder? _selectedOrder;

    public ObservableCollection<ShopOrder> Orders { get; } = [];
    public event PropertyChangedEventHandler? PropertyChanged;

    public ShopOrder? SelectedOrder
    {
        get => _selectedOrder;
        set { _selectedOrder = value; OnPropertyChanged(); }
    }

    public OrdersViewModel(ShopDbContext db, int userId)
    {
        _db = db;
        _userId = userId;
        LoadOrders();
    }

    public void LoadOrders()
    {
        Orders.Clear();
        var orders = _db.Orders.AsNoTracking()
            .Where(order => order.UserId == _userId)
            .Include(order => order.Items)
            .OrderByDescending(order => order.CreatedAt)
            .ToList();

        foreach (var order in orders) Orders.Add(order);
        SelectedOrder = Orders.FirstOrDefault();
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
