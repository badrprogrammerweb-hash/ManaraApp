using Manara.Services.Interfaces;
using ManaraApp.ViewModels.Base;
using ManaraApp.Views.Shell;
using System.Windows;
using System.Windows.Input;

namespace ManaraApp.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private string _username = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading;

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    public ICommand LoginCommand { get; }

    public LoginViewModel(IAuthService authService)
    {
        _authService = authService;
        LoginCommand = new RelayCommand(async () => await ExecuteLoginAsync(), () => !IsLoading);
    }

    private async Task ExecuteLoginAsync()
    {
        ErrorMessage = string.Empty;
        IsLoading = true;

        try
        {
            // Password is retrieved from View code-behind (PasswordBox)
            var user = await _authService.LoginAsync(Username, _pendingPassword);
            if (user == null)
            {
                ErrorMessage = "اسم المستخدم أو كلمة المرور غير صحيحة";
                return;
            }

            var shell = new ShellWindow();
            shell.Show();
            Application.Current.Windows.OfType<Window>()
                .FirstOrDefault(w => w is not ShellWindow)?.Close();
        }
        finally
        {
            IsLoading = false;
            _pendingPassword = string.Empty;
        }
    }

    private string _pendingPassword = string.Empty;
    public void SetPassword(string password) => _pendingPassword = password;
}
