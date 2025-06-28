using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 登录页面
/// </summary>
public partial class LoginView : ContentPage
{
    public LoginView(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /// <summary>
    /// 页面出现时的处理
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is LoginViewModel viewModel)
        {
            // 登录页面出现时可以执行一些初始化操作
            // 例如：检查是否有保存的登录信息、清空之前的输入等
            
            // 清空密码字段（安全考虑）
            viewModel.Password = "";
        }
    }

    /// <summary>
    /// 页面消失时的处理
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (BindingContext is LoginViewModel viewModel)
        {
            // 页面消失时清空敏感信息
            viewModel.Password = "";
        }
    }

    /// <summary>
    /// 用户名输入框获得焦点时的处理
    /// </summary>
    private void OnUsernameEntryFocused(object sender, FocusEventArgs e)
    {
        if (BindingContext is LoginViewModel viewModel)
        {
            // 如果是默认的演示内容，则清空
            if (viewModel.Username == "demo_user")
            {
                viewModel.Username = "";
            }
        }
    }

    /// <summary>
    /// 密码输入框获得焦点时的处理
    /// </summary>
    private void OnPasswordEntryFocused(object sender, FocusEventArgs e)
    {
        if (BindingContext is LoginViewModel viewModel)
        {
            // 如果是默认的演示内容，则清空
            if (viewModel.Password == "demo123")
            {
                viewModel.Password = "";
            }
        }
    }
}
