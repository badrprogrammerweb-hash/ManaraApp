using ManaraApp.ViewModels.Base;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ManaraApp.Navigation;

public class NavigationService : INotifyPropertyChanged
{
    private ViewModelBase? _currentViewModel;

    public ViewModelBase? CurrentViewModel
    {
        get => _currentViewModel;
        private set
        {
            _currentViewModel = value;
            OnPropertyChanged();
        }
    }

    public void NavigateTo(ViewModelBase viewModel) => CurrentViewModel = viewModel;

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
