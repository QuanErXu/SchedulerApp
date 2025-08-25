using Microsoft.Maui.Controls;

namespace Scheduler.Services
{
    /// <summary>
    /// 键盘服务 - 统一处理所有平台的键盘弹出功能
    /// </summary>
    public class KeyboardService
    {
        /// <summary>
        /// 配置输入控件的键盘行为
        /// </summary>
        public static void ConfigureInputControl(InputView inputView, KeyboardType keyboardType = KeyboardType.Default)
        {
            if (inputView == null) return;

            try
            {
                // 设置键盘类型
                inputView.Keyboard = GetKeyboard(keyboardType);

                // 确保基本属性设置正确
                if (inputView is Entry entry)
                {
                    ConfigureEntry(entry);
                }
                else if (inputView is Editor editor)
                {
                    ConfigureEditor(editor);
                }

                // 添加焦点事件处理
                inputView.Focused += OnInputFocused;
                inputView.Unfocused += OnInputUnfocused;

                // 平台特定配置
                ConfigurePlatformSpecific(inputView);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"KeyboardService: 配置输入控件失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 配置 Entry 控件
        /// </summary>
        private static void ConfigureEntry(Entry entry)
        {
            // 确保基本属性
            entry.IsEnabled = true;
            entry.IsReadOnly = false;
            entry.InputTransparent = false;
            entry.ClearButtonVisibility = ClearButtonVisibility.WhileEditing;

            // 添加点击手势以确保焦点
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    entry.Focus();
                });
            };
            entry.GestureRecognizers.Add(tapGesture);
        }

        /// <summary>
        /// 配置 Editor 控件
        /// </summary>
        private static void ConfigureEditor(Editor editor)
        {
            // 确保基本属性
            editor.IsEnabled = true;
            editor.IsReadOnly = false;
            editor.InputTransparent = false;

            // 添加点击手势以确保焦点
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    editor.Focus();
                });
            };
            editor.GestureRecognizers.Add(tapGesture);
        }

        /// <summary>
        /// 获取对应的键盘类型
        /// </summary>
        private static Keyboard GetKeyboard(KeyboardType keyboardType)
        {
            return keyboardType switch
            {
                KeyboardType.Numeric => Keyboard.Numeric,
                KeyboardType.Email => Keyboard.Email,
                KeyboardType.Telephone => Keyboard.Telephone,
                KeyboardType.Url => Keyboard.Url,
                KeyboardType.Chat => Keyboard.Chat,
                _ => Keyboard.Default
            };
        }

        /// <summary>
        /// 输入控件获得焦点时的处理
        /// </summary>
        private static void OnInputFocused(object? sender, FocusEventArgs e)
        {
            if (sender is InputView inputView)
            {
                System.Diagnostics.Debug.WriteLine($"KeyboardService: {inputView.GetType().Name} 获得焦点");

                // 确保键盘显示
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    ShowKeyboard(inputView);
                });
            }
        }

        /// <summary>
        /// 输入控件失去焦点时的处理
        /// </summary>
        private static void OnInputUnfocused(object? sender, FocusEventArgs e)
        {
            if (sender is InputView inputView)
            {
                System.Diagnostics.Debug.WriteLine($"KeyboardService: {inputView.GetType().Name} 失去焦点");
            }
        }

        /// <summary>
        /// 显示键盘（平台特定实现）
        /// </summary>
        private static void ShowKeyboard(InputView inputView)
        {
            try
            {
#if ANDROID
                ShowKeyboardAndroid(inputView);
#elif IOS
                ShowKeyboardiOS(inputView);
#elif WINDOWS
                ShowKeyboardWindows(inputView);
#endif
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"KeyboardService: 显示键盘失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 平台特定配置
        /// </summary>
        private static void ConfigurePlatformSpecific(InputView inputView)
        {
            // 延迟配置，确保控件已完全加载
            inputView.HandlerChanged += (s, e) =>
            {
                if (s is InputView view && view.Handler != null)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        ConfigurePlatformHandler(view);
                    });
                }
            };
        }

        /// <summary>
        /// 配置平台处理器
        /// </summary>
        private static void ConfigurePlatformHandler(InputView inputView)
        {
            try
            {
#if ANDROID
                ConfigureAndroidHandler(inputView);
#elif IOS
                ConfigureiOSHandler(inputView);
#elif WINDOWS
                ConfigureWindowsHandler(inputView);
#endif
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"KeyboardService: 配置平台处理器失败 - {ex.Message}");
            }
        }

#if ANDROID
        /// <summary>
        /// Android 平台显示键盘
        /// </summary>
        private static void ShowKeyboardAndroid(InputView inputView)
        {
            if (inputView.Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText androidView)
            {
                androidView.RequestFocus();
                
                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                if (context != null)
                {
                    var inputMethodManager = context.GetSystemService(Android.Content.Context.InputMethodService) 
                        as Android.Views.InputMethods.InputMethodManager;
                    inputMethodManager?.ShowSoftInput(androidView, Android.Views.InputMethods.ShowFlags.Implicit);
                }
            }
        }

        /// <summary>
        /// 配置 Android 处理器
        /// </summary>
        private static void ConfigureAndroidHandler(InputView inputView)
        {
            if (inputView.Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText androidView)
            {
                androidView.Focusable = true;
                androidView.FocusableInTouchMode = true;
                androidView.Clickable = true;
                androidView.SetCursorVisible(true);
            }
        }
#endif

#if IOS
        /// <summary>
        /// iOS 平台显示键盘
        /// </summary>
        private static void ShowKeyboardiOS(InputView inputView)
        {
            if (inputView.Handler?.PlatformView is UIKit.UITextField textField)
            {
                textField.BecomeFirstResponder();
            }
            else if (inputView.Handler?.PlatformView is UIKit.UITextView textView)
            {
                textView.BecomeFirstResponder();
            }
        }

        /// <summary>
        /// 配置 iOS 处理器
        /// </summary>
        private static void ConfigureiOSHandler(InputView inputView)
        {
            // iOS平台的CanBecomeFirstResponder是只读属性，不需要设置
            if (inputView.Handler?.PlatformView is UIKit.UITextField textField)
            {
                // UITextField默认可以成为第一响应者
                System.Diagnostics.Debug.WriteLine($"KeyboardService iOS: UITextField已配置");
            }
            else if (inputView.Handler?.PlatformView is UIKit.UITextView textView)
            {
                // UITextView默认可以成为第一响应者
                System.Diagnostics.Debug.WriteLine($"KeyboardService iOS: UITextView已配置");
            }
        }
#endif

#if WINDOWS
        /// <summary>
        /// Windows 平台显示键盘
        /// </summary>
        private static void ShowKeyboardWindows(InputView inputView)
        {
            if (inputView.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBox textBox)
            {
                textBox.Focus(Microsoft.UI.Xaml.FocusState.Programmatic);
            }
        }

        /// <summary>
        /// 配置 Windows 处理器
        /// </summary>
        private static void ConfigureWindowsHandler(InputView inputView)
        {
            if (inputView.Handler?.PlatformView is Microsoft.UI.Xaml.Controls.TextBox textBox)
            {
                textBox.IsTabStop = true;
                textBox.TabNavigation = Microsoft.UI.Xaml.Input.KeyboardNavigationMode.Local;
            }
        }
#endif
    }

    /// <summary>
    /// 键盘类型枚举
    /// </summary>
    public enum KeyboardType
    {
        Default,
        Numeric,
        Email,
        Telephone,
        Url,
        Chat
    }
}
