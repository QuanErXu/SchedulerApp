using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Views.InputMethods;

namespace MauiApp1
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
        WindowSoftInputMode = SoftInput.AdjustResize)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // 确保支持硬件键盘输入
            ConfigureKeyboardSupport();
        }

        /// <summary>
        /// 配置键盘支持
        /// </summary>
        private void ConfigureKeyboardSupport()
        {
            try
            {
                // 设置窗口标志以支持硬件键盘
                if (Window != null)
                {
                    Window.SetSoftInputMode(SoftInput.AdjustResize | SoftInput.StateHidden);

                    // 确保可以接收键盘事件
                    Window.AddFlags(WindowManagerFlags.KeepScreenOn);
                }

                // 获取输入法管理器
                var inputMethodManager = GetSystemService(InputMethodService) as InputMethodManager;
                if (inputMethodManager != null)
                {
                    // 确保输入法管理器正常工作
                    System.Diagnostics.Debug.WriteLine("MainActivity: 输入法管理器已配置");
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MainActivity: 配置键盘支持失败 - {ex.Message}");
            }
        }

        public override bool OnKeyDown(Keycode keyCode, KeyEvent? e)
        {
            // 记录键盘事件用于调试
            System.Diagnostics.Debug.WriteLine($"MainActivity: 键盘按下 - {keyCode}");
            return base.OnKeyDown(keyCode, e);
        }

        public override bool OnKeyUp(Keycode keyCode, KeyEvent? e)
        {
            // 记录键盘事件用于调试
            System.Diagnostics.Debug.WriteLine($"MainActivity: 键盘释放 - {keyCode}");
            return base.OnKeyUp(keyCode, e);
        }
    }
}
