using System.ComponentModel;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace EnergyShop.ViewModels;

// Проверка контактов
public class CheckoutViewModel : INotifyPropertyChanged, IDataErrorInfo
{
    private string _customerName;
    private string _phone;
    private string _email;

    public CheckoutViewModel(string name, string phone, string email)
    {
        _customerName = name;
        _phone = phone;
        _email = email;
    }

    public string CustomerName { get => _customerName; set { _customerName = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsValid)); } }
    public string Phone { get => _phone; set { _phone = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsValid)); } }
    public string Email { get => _email; set { _email = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsValid)); } }
    public bool IsValid => string.IsNullOrEmpty(this[nameof(CustomerName)])
                           && string.IsNullOrEmpty(this[nameof(Phone)])
                           && string.IsNullOrEmpty(this[nameof(Email)]);
    public string Error => "";

    public string this[string columnName] => columnName switch
    {
        nameof(CustomerName) when string.IsNullOrWhiteSpace(CustomerName) => "Укажите имя покупателя.",
        nameof(Phone) when !IsPhoneValid(Phone) => "Введите телефон в международном формате, например +7 999 123-45-67.",
        nameof(Email) when !IsEmailValid(Email) => "Введите корректный адрес электронной почты.",
        _ => ""
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    private static bool IsPhoneValid(string phone)
    {
        var trimmedPhone = phone.Trim();
        var digitCount = Regex.Matches(trimmedPhone, @"\d").Count;
        return digitCount is >= 10 and <= 15
               && Regex.IsMatch(trimmedPhone, @"^\+?[0-9()\s.-]+$");
    }

    private static bool IsEmailValid(string email)
    {
        try
        {
            var address = new MailAddress(email.Trim());
            return address.Address.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase)
                   && email.Length <= 254;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
