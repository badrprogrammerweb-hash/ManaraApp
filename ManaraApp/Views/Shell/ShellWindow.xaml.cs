using ManaraApp.ViewModels;
using System.Windows;

namespace ManaraApp.Views.Shell;

public partial class ShellWindow : Window
{
    public ShellWindow()
    {
        InitializeComponent();
        DataContext = App.Services.GetService(typeof(ShellViewModel)) as ShellViewModel;
    }
}
