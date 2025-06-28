using Scheduler.Views;

namespace Scheduler
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // 注册雇主管理页面路由
            Routing.RegisterRoute("EmployerView", typeof(EmployerView));
            Routing.RegisterRoute("AllEmployer", typeof(AllEmployer));
        }
    }
}
