using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Scheduler.Services;
using Scheduler.ViewModels;
using Scheduler.Views;

namespace Scheduler;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 注册服务
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<SampleDataService>();

        // 注册业务服务
        builder.Services.AddTransient<PayrollService>();
        builder.Services.AddTransient<ShiftManagementService>();
        builder.Services.AddTransient<NotificationService>();
        builder.Services.AddTransient<DataValidationService>();
        builder.Services.AddTransient<BackupService>();

        // 注册ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<CalendarViewModel>();
        builder.Services.AddTransient<LogViewModel>();
        builder.Services.AddTransient<PayViewModel>();
        builder.Services.AddTransient<SetViewModel>();
        builder.Services.AddTransient<EmployerViewModel>();
        builder.Services.AddTransient<AllEmployerViewModel>();

        // 注册Views
        builder.Services.AddTransient<LoginView>();
        builder.Services.AddTransient<HomeView>();
        builder.Services.AddTransient<CalendarView>();
        builder.Services.AddTransient<LogView>();
        builder.Services.AddTransient<PayView>();
        builder.Services.AddTransient<SetView>();
        builder.Services.AddTransient<EmployerView>();
        builder.Services.AddTransient<AllEmployer>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
