using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using EnergyShop.Data;
using EnergyShop.Models;
using Microsoft.EntityFrameworkCore;

namespace EnergyShop.ViewModels;

// Логика магазина
public class MainViewModel : INotifyPropertyChanged
{
    private readonly ShopDbContext _db;
    private readonly ShopUser _user;
    private readonly OrdersViewModel _ordersViewModel;
    private string _searchText = "";
    private string _selectedCategory = "Все категории";
    private string _statusMessage = "";
    private bool _isCartVisible;

    public ObservableCollection<Product> Products { get; } = [];
    public ObservableCollection<CartLine> CartItems { get; } = [];
    public ObservableCollection<string> Categories { get; } = ["Все категории", "Классический", "Фруктовый", "Без сахара"];
    public int CartCount => _cart.Values.Sum();
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly Dictionary<int, int> _cart = [];
    public RelayCommand AddToCartCommand { get; }
    public RelayCommand RemoveFromCartCommand { get; }
    public RelayCommand CheckoutCommand { get; }
    public RelayCommand ToggleCartCommand { get; }
    public RelayCommand ShowCatalogCommand { get; }
    public RelayCommand ShowCartCommand { get; }
    public RelayCommand ShowOrdersCommand { get; }

    public OrdersViewModel Orders => _ordersViewModel;
    public string UserName => _user.Name;
    public bool IsOrdersVisible => _activeSection == "Orders";
    private string _activeSection = "Catalog";

    public bool IsCatalogVisible => _activeSection == "Catalog";
    public bool IsCartVisible
    {
        get => _isCartVisible;
        private set
        {
            if (_isCartVisible == value) return;
            _isCartVisible = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCatalogVisible));
            OnPropertyChanged(nameof(CartButtonLabel));
        }
    }
    public string CartButtonLabel => IsCartVisible ? "В каталог" : "Корзина";

    public string SearchText
    {
        get => _searchText;
        set { if (_searchText == value) return; _searchText = value; OnPropertyChanged(); LoadProducts(); }
    }

    public string SelectedCategory
    {
        get => _selectedCategory;
        set { if (_selectedCategory == value) return; _selectedCategory = value; OnPropertyChanged(); LoadProducts(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set { _statusMessage = value; OnPropertyChanged(); }
    }

    public MainViewModel(ShopDbContext db, ShopUser user)
    {
        _db = db;
        _user = user;
        _ordersViewModel = new OrdersViewModel(db, user.Id);
        AddToCartCommand = new RelayCommand(AddToCart);
        RemoveFromCartCommand = new RelayCommand(RemoveFromCart);
        CheckoutCommand = new RelayCommand(_ => Checkout());
        ShowCatalogCommand = new RelayCommand(_ => ShowSection("Catalog"));
        ShowCartCommand = new RelayCommand(_ => ShowSection("Cart"));
        ShowOrdersCommand = new RelayCommand(_ => ShowSection("Orders"));
        ToggleCartCommand = ShowCartCommand;
        LoadProducts();
    }

    private void LoadProducts()
    {
        var search = SearchText.Trim();
        var products = _db.Products.AsNoTracking().ToList()
            .Where(p => (SelectedCategory == "Все категории" || p.Category == SelectedCategory)
                && (search.Length == 0 || p.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase)
                    || p.Flavor.Contains(search, StringComparison.CurrentCultureIgnoreCase)))
            .OrderBy(p => p.Name).ToList();
        Products.Clear();
        foreach (var product in products) Products.Add(product);
        StatusMessage = $"Найдено товаров: {Products.Count}";
    }

    private void AddToCart(object? parameter)
    {
        if (parameter is not Product product) return;
        var count = _cart.GetValueOrDefault(product.Id);
        if (count >= product.StockQuantity) { StatusMessage = "Товар закончился на складе."; return; }
        _cart[product.Id] = count + 1;
        RefreshCart();
        OnPropertyChanged(nameof(CartCount));
        StatusMessage = $"{product.Name} добавлен в корзину.";
    }

    private void RemoveFromCart(object? parameter)
    {
        if (parameter is not CartLine line || !_cart.TryGetValue(line.ProductId, out var quantity)) return;
        if (quantity <= 1) _cart.Remove(line.ProductId);
        else _cart[line.ProductId] = quantity - 1;
        RefreshCart();
        OnPropertyChanged(nameof(CartCount));
        StatusMessage = "Количество товара в корзине изменено.";
    }

    private void RefreshCart()
    {
        var products = _db.Products.AsNoTracking().ToDictionary(product => product.Id);
        CartItems.Clear();
        foreach (var (productId, quantity) in _cart)
        {
            if (products.TryGetValue(productId, out var product))
                CartItems.Add(new CartLine(product.Id, product.Name, product.Price, quantity));
        }
        OnPropertyChanged(nameof(CartTotal));
    }

    public decimal CartTotal => CartItems.Sum(item => item.LineTotal);

    private void Checkout()
    {
        if (_cart.Count == 0) { StatusMessage = "Корзина пуста."; return; }
        var checkoutWindow = new CheckoutWindow(_user) { Owner = Application.Current.MainWindow };
        if (checkoutWindow.ShowDialog() != true) return;

        using var transaction = _db.Database.BeginTransaction();
        ShopOrder order;
        try
        {
            order = new ShopOrder
            {
                UserId = _user.Id,
                CreatedAt = DateTime.Now,
                CustomerName = checkoutWindow.CustomerName,
                Phone = checkoutWindow.Phone,
                Email = checkoutWindow.Email
            };
            foreach (var (id, quantity) in _cart)
            {
                var product = _db.Products.Single(p => p.Id == id);
                if (product.StockQuantity < quantity)
                {
                    transaction.Rollback();
                    _db.ChangeTracker.Clear();
                    StatusMessage = $"Недостаточно товара «{product.Name}». Заказ не оформлен.";
                    LoadProducts();
                    return;
                }
                product.StockQuantity -= quantity;
                order.Items.Add(new OrderItem { ProductId = id, ProductName = product.Name, Quantity = quantity, UnitPrice = product.Price });
                order.Total += product.Price * quantity;
            }

            new UserService(_db).SavePhone(_user.Id, checkoutWindow.Phone);
            _db.Orders.Add(order);
            _db.SaveChanges();
            transaction.Commit();
        }
        catch (DbUpdateException)
        {
            transaction.Rollback();
            _db.ChangeTracker.Clear();
            LoadProducts();
            StatusMessage = "Не удалось сохранить заказ. Данные не изменены.";
            MessageBox.Show(StatusMessage, "Ошибка оформления", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        _user.Phone = checkoutWindow.Phone;
        _cart.Clear();
        RefreshCart();
        OnPropertyChanged(nameof(CartCount));
        StatusMessage = $"Заказ №{order.Id} оформлен на сумму {order.Total:N0} ₽.";
        ShowSection("Catalog");
        LoadProducts();
        MessageBox.Show(StatusMessage, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
        _ordersViewModel.LoadOrders();
    }

    private void ShowSection(string section)
    {
        _activeSection = section;
        IsCartVisible = section == "Cart";
        OnPropertyChanged(nameof(IsOrdersVisible));
        OnPropertyChanged(nameof(IsCatalogVisible));
        if (section == "Orders") _ordersViewModel.LoadOrders();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public record CartLine(int ProductId, string Name, decimal Price, int Quantity)
{
    public decimal LineTotal => Price * Quantity;
}
