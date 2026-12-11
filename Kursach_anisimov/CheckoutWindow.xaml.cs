using System.Windows;
using EnergyShop.ViewModels;

namespace EnergyShop;

public partial class CheckoutWindow : Window
{
    private readonly CheckoutViewModel _viewModel = new();

    public CheckoutWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    public string CustomerName => _viewModel.CustomerName.Trim();
    public string Phone => _viewModel.Phone.Trim();
    public string Email => _viewModel.Email.Trim();

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!_viewModel.IsValid)
        {
            MessageBox.Show("Проверьте имя, телефон и адрес электронной почты.", "Некорректные данные",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DialogResult = true;
    }
}
