using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Scheduler.Services;
using Scheduler.ViewModels;
using Scheduler.Views;

namespace Scheduler.DesignData;

/// <summary>
/// 设计时应用程序配置，用于XAML预览器
/// </summary>
public static class DesignTimeApp
{
    private static MauiApp? _app;

    /// <summary>
    /// 获取设计时应用程序实例
    /// </summary>
    public static MauiApp GetApp()
    {
        if (_app == null)
        {
            try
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

                // 配置设计时服务
                ConfigureDesignTimeServices(builder.Services);

                _app = builder.Build();
            }
            catch (Exception ex)
            {
                // 设计时错误处理
                System.Diagnostics.Debug.WriteLine($"设计时应用程序初始化错误: {ex.Message}");
                throw;
            }
        }

        return _app;
    }

    /// <summary>
    /// 配置设计时服务
    /// </summary>
    private static void ConfigureDesignTimeServices(IServiceCollection services)
    {
        // 添加设计时数据服务
        services.AddSingleton<SampleDataService>();
        services.AddSingleton<LocalizationService>();
        services.AddSingleton<DataValidationService>();
        services.AddSingleton<NotificationService>();

        // 添加ViewModels
        services.AddTransient<HomeViewModel>();
        services.AddTransient<CalendarViewModel>();
        services.AddTransient<LogViewModel>();
        services.AddTransient<PayViewModel>();
        services.AddTransient<SetViewModel>();
        services.AddTransient<LoginViewModel>();

        // 添加Views
        services.AddTransient<HomeView>();
        services.AddTransient<CalendarView>();
        services.AddTransient<LogView>();
        services.AddTransient<PayView>();
        services.AddTransient<SetView>();
        services.AddTransient<LoginView>();

        // 添加日志记录
        services.AddLogging(configure => configure.AddDebug());
    }
}
