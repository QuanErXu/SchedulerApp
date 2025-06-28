using Scheduler.Services;

namespace Scheduler
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());

            // 初始化示例数据
            Task.Run(async () =>
            {
                try
                {
                    var sampleDataService = Handler?.MauiContext?.Services?.GetService<SampleDataService>();
                    if (sampleDataService != null)
                    {
                        await sampleDataService.InitializeSampleDataAsync();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"初始化数据失败: {ex.Message}");
                }
            });

            return window;
        }
    }
}