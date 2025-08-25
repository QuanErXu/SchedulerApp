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

            // 数据库将在首次使用时自动初始化

            return window;
        }
    }
}