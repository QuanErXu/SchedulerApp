using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Plugin.LocalNotification;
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
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // 注册核心服务
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<LocalizationService>();

        // 注册业务服务
        builder.Services.AddTransient<PayrollService>();
        builder.Services.AddTransient<ShiftManagementService>();
        builder.Services.AddTransient<DemoDataService>();

        // 注册通知服务（接口和实现）
        builder.Services.AddTransient<Scheduler.Services.INotificationService, Scheduler.Services.NotificationService>();
        builder.Services.AddTransient<Scheduler.Services.NotificationService>();
        builder.Services.AddTransient<Scheduler.Services.INotificationSettingsService, Scheduler.Services.NotificationSettingsService>();
        builder.Services.AddTransient<Scheduler.Services.NotificationSettingsService>();
        builder.Services.AddSingleton<NotificationScheduler>();
        builder.Services.AddSingleton<AppInitializationService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddTransient<PermissionService>();
        builder.Services.AddTransient<NotificationTestService>();
        builder.Services.AddTransient<DataValidationService>();
        builder.Services.AddTransient<BackupService>();
        builder.Services.AddTransient<DatabaseConnectionTester>();
        builder.Services.AddTransient<TodoService>();
        builder.Services.AddTransient<IScreenshotService, ScreenshotService>();
        builder.Services.AddTransient<ScreenshotTestService>();

        // 注册自动关闭提示服务
        builder.Services.AddTransient<IAutoCloseAlertService, AutoCloseAlertService>();

        // 注册键盘服务（平台特定）
#if ANDROID
        builder.Services.AddTransient<IKeyboardService, Platforms.Android.KeyboardService>();
#else
        // 其他平台可以添加默认实现或空实现
        builder.Services.AddTransient<IKeyboardService, Services.DefaultKeyboardService>();
#endif

        // 注册ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<CalendarViewModel>();
        builder.Services.AddTransient<LogViewModel>();
        builder.Services.AddTransient<PayViewModel>();
        builder.Services.AddTransient<SetViewModel>();
        builder.Services.AddTransient<DatabaseTestViewModel>();
        builder.Services.AddTransient<EmployerViewModel>();
        builder.Services.AddTransient<AllEmployerViewModel>();
        builder.Services.AddTransient<EditEmployerViewModel>();
        builder.Services.AddTransient<SimpleShiftViewModel>();
        builder.Services.AddTransient<ShiftListViewModel>();
        builder.Services.AddTransient<ShiftManagementViewModel>();
        builder.Services.AddTransient<TodoListViewModel>();
        builder.Services.AddTransient<PaymentTodoViewModel>();
        builder.Services.AddTransient<AllPaymentRecordsViewModel>();
        builder.Services.AddTransient<NotificationSettingsViewModel>();
        builder.Services.AddTransient<NotificationHistoryViewModel>();
        builder.Services.AddTransient<NotificationTestViewModel>();
        builder.Services.AddTransient<ScreenshotTestViewModel>();

        // 注册Views
        builder.Services.AddTransient<LoginView>();
        builder.Services.AddTransient<HomeView>();
        builder.Services.AddTransient<CalendarView>();
        builder.Services.AddTransient<LogView>();
        builder.Services.AddTransient<PayView>();
        builder.Services.AddTransient<SetView>();
        builder.Services.AddTransient<EmployerView>();
        builder.Services.AddTransient<AllEmployer>();
        builder.Services.AddTransient<EditEmployerView>();
        builder.Services.AddTransient<SimpleShiftView>();
        builder.Services.AddTransient<SimpleShiftViewMinimal>();
        builder.Services.AddTransient<SimpleShiftViewSimple>();
        builder.Services.AddTransient<TestSimpleShiftView>();
        builder.Services.AddTransient<ShiftListView>();
        builder.Services.AddTransient<ShiftManagementView>();
        builder.Services.AddTransient<DatabaseTestView>();
        builder.Services.AddTransient<TodoListView>();
        builder.Services.AddTransient<PaymentTodoView>();
        builder.Services.AddTransient<AllPaymentRecordsView>();
        builder.Services.AddTransient<NotificationSettingsView>();
        builder.Services.AddTransient<NotificationTestView>();
        builder.Services.AddTransient<NotificationHistoryView>();
        builder.Services.AddTransient<ScreenshotTestView>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
