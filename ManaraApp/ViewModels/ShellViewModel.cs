using Manara.Domain.Entities;
using Manara.Services.Interfaces;
using ManaraApp.Navigation;
using ManaraApp.ViewModels.Base;
using ManaraApp.ViewModels.Dashboard;
using ManaraApp.ViewModels.Students;
using ManaraApp.ViewModels.Attendance;
using ManaraApp.ViewModels.Grades;
using ManaraApp.ViewModels.Teachers;
using ManaraApp.ViewModels.Schedule;
using ManaraApp.ViewModels.Finance;
using ManaraApp.ViewModels.Reports;
using ManaraApp.ViewModels.Settings;
using System.Windows.Input;

namespace ManaraApp.ViewModels;

public class ShellViewModel : ViewModelBase
{
    private readonly IAuthService _authService;
    private readonly NavigationService _navigation;
    private string _activeSection = "dashboard";

    public NavigationService Navigation => _navigation;

    public string UserFullName => _authService.CurrentUser?.FullName ?? string.Empty;
    public string UserRoleAr => _authService.CurrentUser?.Role?.NameAr ?? string.Empty;
    public string UserInitials => UserFullName.Length >= 2 ? UserFullName[..2] : UserFullName;

    public string ActiveSection
    {
        get => _activeSection;
        set => SetProperty(ref _activeSection, value);
    }

    public ICommand NavigateDashboardCommand { get; }
    public ICommand NavigateStudentsCommand { get; }
    public ICommand NavigateAttendanceCommand { get; }
    public ICommand NavigateGradesCommand { get; }
    public ICommand NavigateTeachersCommand { get; }
    public ICommand NavigateScheduleCommand { get; }
    public ICommand NavigateFinanceCommand { get; }
    public ICommand NavigateReportsCommand { get; }
    public ICommand NavigateSettingsCommand { get; }
    public ICommand LogoutCommand { get; }

    public ShellViewModel(IAuthService authService, NavigationService navigation)
    {
        _authService = authService;
        _navigation = navigation;

        NavigateDashboardCommand = new RelayCommand(() => Navigate("dashboard", new DashboardViewModel()));
        NavigateStudentsCommand = new RelayCommand(() => Navigate("students", new StudentListViewModel()));
        NavigateAttendanceCommand = new RelayCommand(() => Navigate("attendance", new AttendanceViewModel()));
        NavigateGradesCommand = new RelayCommand(() => Navigate("grades", new GradesViewModel()));
        NavigateTeachersCommand = new RelayCommand(() => Navigate("teachers", new TeachersViewModel()));
        NavigateScheduleCommand = new RelayCommand(() => Navigate("schedule", new ScheduleViewModel()));
        NavigateFinanceCommand = new RelayCommand(() => Navigate("finance", new FinanceViewModel()));
        NavigateReportsCommand = new RelayCommand(() => Navigate("reports", new ReportsViewModel()));
        NavigateSettingsCommand = new RelayCommand(() => Navigate("settings", new SettingsViewModel()));
        LogoutCommand = new RelayCommand(ExecuteLogout);

        // Start on Dashboard
        Navigate("dashboard", new DashboardViewModel());
    }

    private void Navigate(string section, ViewModelBase vm)
    {
        ActiveSection = section;
        _navigation.NavigateTo(vm);
    }

    private void ExecuteLogout()
    {
        _authService.Logout();
        var login = new Views.Login.LoginWindow();
        login.Show();
        System.Windows.Application.Current.Windows.OfType<System.Windows.Window>()
            .FirstOrDefault(w => w is Views.Shell.ShellWindow)?.Close();
    }
}
