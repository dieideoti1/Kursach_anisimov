using System.Net.Mail;
using System.Windows;
using EnergyShop.Data;
using EnergyShop.Models;

namespace EnergyShop;

// Вход в магазин
public partial class LoginWindow : Window
{
    private readonly UserService _users;
    private bool _isRegistering;

    public ShopUser? CurrentUser { get; private set; }

    public LoginWindow(UserService users)
    {
        InitializeComponent();
        _users = users;
    }

    private void Switch_Click(object sender, RoutedEventArgs e)
    {
        _isRegistering = !_isRegistering;
        NameLabel.Visibility = _isRegistering ? Visibility.Visible : Visibility.Collapsed;
        NameBox.Visibility = _isRegistering ? Visibility.Visible : Visibility.Collapsed;
        SubmitButton.Content = _isRegistering ? "Зарегистрироваться" : "Войти";
        SwitchButton.Content = _isRegistering ? "Уже есть аккаунт" : "Создать аккаунт";
        StatusText.Text = "";
    }

    private void Submit_Click(object sender, RoutedEventArgs e)
    {
        var email = EmailBox.Text.Trim();
        var password = PasswordBox.Password;
        if (!IsEmailValid(email)) { StatusText.Text = "Введите корректную почту."; return; }
        if (password.Length < 8 || password.Length > 1024)
        {
            StatusText.Text = "Пароль должен содержать от 8 до 1024 символов.";
            return;
        }

        if (_isRegistering)
        {
            var name = NameBox.Text.Trim();
            if (name.Length == 0) { StatusText.Text = "Введите имя."; return; }
            var error = _users.Register(name, email, password);
            if (error is not null) { StatusText.Text = error; return; }
            CurrentUser = _users.Login(email, password);
            if (CurrentUser is null)
            {
                StatusText.Text = "Аккаунт создан. Войдите с указанными данными.";
                Switch_Click(sender, e);
                return;
            }
            DialogResult = true;
            return;
        }

        CurrentUser = _users.Login(email, password);
        if (CurrentUser is null) { StatusText.Text = "Неверная почта или пароль."; return; }
        DialogResult = true;
    }

    private static bool IsEmailValid(string email)
    {
        try { return new MailAddress(email).Address == email && email.Length <= 254; }
        catch (FormatException) { return false; }
    }
}
