using Scheduler.Views;
using Scheduler.Services;

namespace Scheduler
{
    public partial class AppShell : Shell
    {
        private AppInitializationService? _appInitializationService;
        private bool _isInitialized = false;

        public AppShell()
        {
            InitializeComponent();

            // 注册雇主管理页面路由
            Routing.RegisterRoute("EmployerView", typeof(EmployerView));
            Routing.RegisterRoute("AllEmployer", typeof(AllEmployer));
            Routing.RegisterRoute("EditEmployer", typeof(EditEmployerView));

            // 注册班次管理页面路由
            Routing.RegisterRoute("SimpleShift", typeof(SimpleShiftView));
            Routing.RegisterRoute("SimpleShiftMinimal", typeof(SimpleShiftViewMinimal));
            Routing.RegisterRoute("SimpleShiftSimple", typeof(SimpleShiftViewSimple));
            Routing.RegisterRoute("TestSimpleShift", typeof(TestSimpleShiftView));
            Routing.RegisterRoute("ShiftList", typeof(ShiftListView));
            Routing.RegisterRoute("ShiftManagement", typeof(ShiftManagementView));

            // 注册数据库测试页面路由
            Routing.RegisterRoute("DatabaseTest", typeof(DatabaseTestView));

            // 注册待办事项管理页面路由
            Routing.RegisterRoute("TodoList", typeof(TodoListView));
            Routing.RegisterRoute("PaymentTodo", typeof(PaymentTodoView));

            // 注册支付记录管理页面路由
            Routing.RegisterRoute("AllPaymentRecords", typeof(AllPaymentRecordsView));

            // 注册通知管理页面路由
            Routing.RegisterRoute("NotificationSettings", typeof(NotificationSettingsView));
            Routing.RegisterRoute("NotificationHistory", typeof(NotificationHistoryView));
            Routing.RegisterRoute("NotificationTest", typeof(NotificationTestView));

            // 注册截图测试页面路由
            Routing.RegisterRoute("ScreenshotTest", typeof(ScreenshotTestView));

            System.Diagnostics.Debug.WriteLine("AppShell: 路由注册完成");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // 只初始化一次
            if (_isInitialized)
                return;

            try
            {
                // 获取初始化服务
                _appInitializationService = Handler?.MauiContext?.Services?.GetService<AppInitializationService>();

                // 初始化应用
                if (_appInitializationService != null && !_appInitializationService.IsInitialized)
                {
                    await _appInitializationService.InitializeAsync();
                }

                _isInitialized = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"应用初始化失败: {ex.Message}");
                // 可以在这里显示错误消息给用户
                _isInitialized = true; // 避免重复尝试
            }
        }
    }
}
