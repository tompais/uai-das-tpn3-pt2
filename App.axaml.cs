using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using UaiDasTpn3Pt2.DataAccess;
using UaiDasTpn3Pt2.Services;
using UaiDasTpn3Pt2.ViewModels;

namespace UaiDasTpn3Pt2;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Setup dependency injection
            var services = new ServiceCollection();

            // Register services
            services.AddSingleton<DatabaseConnection>();
            services.AddSingleton<UserRepository>();
            services.AddSingleton<ProductRepository>();
            services.AddSingleton<CategoryRepository>();
            services.AddSingleton<ActivityLogRepository>();
            services.AddSingleton<AuthService>();
            services.AddSingleton<ProductService>();

            var serviceProvider = services.BuildServiceProvider();

            // Create MainWindow with proper DI
            var mainWindow = new MainWindow();

            // Create and set the main view model with dependencies
            var authService = serviceProvider.GetRequiredService<AuthService>();
            var productService = serviceProvider.GetRequiredService<ProductService>();
            var logRepository = serviceProvider.GetRequiredService<ActivityLogRepository>();

            mainWindow.DataContext = new MainWindowViewModel(authService, productService, logRepository);

            desktop.MainWindow = mainWindow;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
