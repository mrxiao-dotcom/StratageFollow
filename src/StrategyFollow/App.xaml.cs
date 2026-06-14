using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using StrategyFollow.Services.Api;
using StrategyFollow.Services.Config;
using StrategyFollow.Services.Ctp;
using StrategyFollow.Services.Database;
using StrategyFollow.Services.Notifications;
using StrategyFollow.Services.Trading;
using StrategyFollow.ViewModels;
using Application = System.Windows.Application;
using MessageBox = System.Windows.MessageBox;
using StartupEventArgs = System.Windows.StartupEventArgs;
using ExitEventArgs = System.Windows.ExitEventArgs;

namespace StrategyFollow;

public partial class App : Application
{
    public IServiceProvider ServiceProvider { get; private set; } = null!;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs", "app-.log");
        Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);
        
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(logPath, rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Log.Information("应用程序启动...");

        try
        {
            var services = new ServiceCollection();
            
            var dbConnection = $"Data Source={Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "strategy_follow.db")}";
            
            services.AddSingleton<ILoggerFactory>(sp => LoggerFactory.Create(b => b.AddSerilog()));
            services.AddSingleton(typeof(ILogger<>), typeof(Logger<>));
            services.AddSingleton(sp => new DatabaseService(dbConnection, sp.GetRequiredService<ILogger<DatabaseService>>()));
            services.AddSingleton(sp => new ConfigService(sp.GetRequiredService<ILogger<ConfigService>>(), sp.GetRequiredService<DatabaseService>()));
            services.AddSingleton(sp => new StrategyApiService(sp.GetRequiredService<ILogger<StrategyApiService>>()));
            services.AddSingleton(sp => new CtpService(sp.GetRequiredService<ILogger<CtpService>>(), sp.GetRequiredService<ILoggerFactory>(), sp.GetRequiredService<DatabaseService>()));
            services.AddSingleton(sp => new CtpProfileService(dbConnection, sp.GetRequiredService<ILogger<CtpProfileService>>()));
            services.AddSingleton(sp => new CtpProfileManager(
                sp.GetRequiredService<ILogger<CtpProfileManager>>(),
                sp.GetRequiredService<ILoggerFactory>(),
                sp.GetRequiredService<CtpProfileService>()));
            services.AddSingleton(sp => new FeishuNotificationService(
                sp.GetRequiredService<ILogger<FeishuNotificationService>>(),
                sp.GetRequiredService<ConfigService>()));
            services.AddSingleton(sp => new PositionSizeCalculator(
                sp.GetRequiredService<ILogger<PositionSizeCalculator>>(),
                sp.GetRequiredService<DatabaseService>(),
                sp.GetRequiredService<ConfigService>()));
            services.AddSingleton(sp => new TradingEngine(
                sp.GetRequiredService<ILogger<TradingEngine>>(),
                sp.GetRequiredService<DatabaseService>(),
                sp.GetRequiredService<CtpService>(),
                sp.GetRequiredService<StrategyApiService>(),
                sp.GetRequiredService<FeishuNotificationService>(),
                sp.GetRequiredService<PositionSizeCalculator>()));
            services.AddSingleton(sp => new MainViewModel(
                sp.GetRequiredService<ILogger<MainViewModel>>(),
                sp.GetRequiredService<DatabaseService>(),
                sp.GetRequiredService<ConfigService>(),
                sp.GetRequiredService<StrategyApiService>(),
                sp.GetRequiredService<CtpService>(),
                sp.GetRequiredService<CtpProfileManager>(),
                sp.GetRequiredService<CtpProfileService>(),
                sp.GetRequiredService<TradingEngine>()));

            ServiceProvider = services.BuildServiceProvider();

            var dbInitializer = new DatabaseInitializer(dbConnection, ServiceProvider.GetRequiredService<ILogger<DatabaseInitializer>>());
            await dbInitializer.InitializeAsync();

            var mainViewModel = ServiceProvider.GetRequiredService<MainViewModel>();
            var mainWindow = new MainWindow();
            mainWindow.DataContext = mainViewModel;
            MainWindow = mainWindow;
            mainWindow.Show();

            await mainViewModel.InitializeAsync();
            
            Log.Information("应用程序启动完成");
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "应用程序启动失败");
            MessageBox.Show($"应用程序启动失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("应用程序退出...");
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
