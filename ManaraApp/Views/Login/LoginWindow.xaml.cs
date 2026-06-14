using ManaraApp.ViewModels;
using System.Windows;

namespace ManaraApp.Views.Login;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        DataContext = App.Services.GetService(typeof(LoginViewModel)) as LoginViewModel;
    }

    private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.SetPassword(PasswordBox.Password);
    }
}
