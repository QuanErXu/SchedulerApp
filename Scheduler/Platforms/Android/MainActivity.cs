using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Views.InputMethods;

namespace Scheduler
{
    [Activity(
        Theme = "@style/Maui.SplashTheme",
        MainLauncher = true,
        ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density,
        WindowSoftInputMode = SoftInput.AdjustResize | SoftInput.StateVisible)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // 确保支持硬件键盘输入
            ConfigureKeyboardSupport();
        }

        /// <summary>
        /// 配置键盘支持 - 强制显示软键盘版本
        /// </summary>
        private void ConfigureKeyboardSupport()
        {
            try
            {
                // 强制显示软键盘配置（适用于虚拟机测试）
                if (Window != null)
                {
                    // 使用强制显示键盘的配置
                    Window.SetSoftInputMode(SoftInput.AdjustResize | SoftInput.StateVisible);
                    System.Diagnostics.Debug.WriteLine("MainActivity: 使用强制显示键盘配置");
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MainActivity: 配置键盘支持失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 强制显示软键盘的方法
        /// </summary>
        public void ForceShowSoftKeyboard()
        {
            try
            {
                var inputMethodManager = (InputMethodManager?)GetSystemService(InputMethodService);
                if (inputMethodManager != null && CurrentFocus != null)
                {
                    inputMethodManager.ShowSoftInput(CurrentFocus, ShowFlags.Forced);
                    System.Diagnostics.Debug.WriteLine("MainActivity: 强制显示软键盘");
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"MainActivity: 强制显示软键盘失败 - {ex.Message}");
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
