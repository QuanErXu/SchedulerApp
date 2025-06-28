using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 登录页面视图模型
    /// </summary>
    public partial class LoginViewModel : BaseViewModel
    {
        public LoginViewModel()
        {
            Title = "Login";

            // 设置默认占位符内容（测试阶段）
            Username = "demo_user";
            Password = "demo123";

            // 监听属性变化
            PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(IsBusy))
                {
                    OnPropertyChanged(nameof(IsLoginEnabled));
                }
            };
        }

        #region Observable Properties

        /// <summary>
        /// 用户名
        /// </summary>
        [ObservableProperty]
        private string username = string.Empty;

        /// <summary>
        /// 密码
        /// </summary>
        [ObservableProperty]
        private string password = string.Empty;

        /// <summary>
        /// 是否显示密码
        /// </summary>
        [ObservableProperty]
        private bool isPasswordVisible = false;

        /// <summary>
        /// 记住我选项
        /// </summary>
        [ObservableProperty]
        private bool rememberMe = false;

        /// <summary>
        /// 登录按钮是否可用
        /// </summary>
        public bool IsLoginEnabled => !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password) && !IsBusy;

        #endregion

        #region Commands

        /// <summary>
        /// 登录命令
        /// </summary>
        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            await SafeExecuteAsync(async () =>
            {
                // 测试阶段：简单验证，任何非空用户名密码都可以登录
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    await ShowErrorAsync("Please enter both username and password.", "Login Required");
                    return;
                }

                // 模拟登录过程
                await Task.Delay(1000); // 模拟网络请求延迟

                // 测试阶段：直接导航到主页面
                await Shell.Current.GoToAsync("//Home");
                
                // 清空密码（安全考虑）
                Password = "";
                
                await ShowSuccessAsync("Login successful!", "Welcome");
            });
        }

        /// <summary>
        /// 切换密码可见性命令
        /// </summary>
        [RelayCommand]
        private void TogglePasswordVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
        }

        /// <summary>
        /// 忘记密码命令
        /// </summary>
        [RelayCommand]
        private async Task ForgotPasswordAsync()
        {
            await ShowSuccessAsync("Password reset feature coming soon!", "Forgot Password");
        }

        /// <summary>
        /// 注册命令
        /// </summary>
        [RelayCommand]
        private async Task RegisterAsync()
        {
            await ShowSuccessAsync("Registration feature coming soon!", "Register");
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 属性变化处理
        /// </summary>
        partial void OnUsernameChanged(string value)
        {
            OnPropertyChanged(nameof(IsLoginEnabled));
        }

        /// <summary>
        /// 属性变化处理
        /// </summary>
        partial void OnPasswordChanged(string value)
        {
            OnPropertyChanged(nameof(IsLoginEnabled));
        }



        #endregion
    }
}
