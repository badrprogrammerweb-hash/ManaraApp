using Manara.Data;
using Manara.Data.Seed;
using Manara.Services.Implementations;
using Manara.Services.Interfaces;
using ManaraApp.Navigation;
using ManaraApp.ViewModels;
using ManaraApp.Views.Login;
using ManaraApp.Views.Shell;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace ManaraApp;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    private async void OnStartup(object sender, StartupEventArgs e)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        services.AddDbContext<ManaraDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("ManaraDb")));

        services.AddSingleton<IAuthService, AuthService>();
        services.AddSingleton<NavigationService>();
        services.AddTransient<LoginViewModel>();
        services.AddTransient<ShellViewModel>();

        Services = services.BuildServiceProvider();

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ManaraDbContext>();
        await DbInitializer.SeedAsync(context);

        new LoginWindow().Show();
    }
}
