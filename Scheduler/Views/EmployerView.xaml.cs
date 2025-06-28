using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 雇主信息编辑页面
/// </summary>
[QueryProperty(nameof(EmployerId), "employerId")]
public partial class EmployerView : ContentPage
{
    private readonly EmployerViewModel _viewModel;

    public EmployerView(EmployerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        // 配置Entry控件的键盘输入处理
        ConfigureKeyboardHandling();
    }

    /// <summary>
    /// 雇主ID查询参数
    /// </summary>
    public string EmployerId
    {
        set
        {
            if (int.TryParse(value, out int employerId))
            {
                // 在页面出现时初始化
                Loaded += async (s, e) => await _viewModel.InitializeAsync(employerId);
            }
            else
            {
                // 新增模式
                Loaded += async (s, e) => await _viewModel.InitializeAsync();
            }
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 如果没有通过查询参数初始化，则使用默认初始化
        if (_viewModel.PageTitle == "新增雇主" && _viewModel.EmployerId == 0)
        {
            await _viewModel.InitializeAsync();
        }
    }

    /// <summary>
    /// 配置键盘输入处理
    /// </summary>
    private void ConfigureKeyboardHandling()
    {
        try
        {
            // 设置初始焦点到第一个Entry
            Loaded += (s, e) =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    NameEntry?.Focus();
                });
            };

            // 为所有Entry控件配置焦点和键盘处理
            ConfigureEntryKeyboardHandling(NameEntry);
            ConfigureEntryKeyboardHandling(ContactInfoEntry);
            ConfigureEntryKeyboardHandling(WorkLocationEntry);
            ConfigureEntryKeyboardHandling(HourlyRateEntry);
            ConfigureEntryKeyboardHandling(OvertimeMultiplierEntry);
            ConfigureEntryKeyboardHandling(PaymentCycleDaysEntry);

            // 配置Editor控件
            ConfigureEditorKeyboardHandling(NotesEditor);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"EmployerView: 配置键盘处理失败 - {ex.Message}");
        }
    }

    /// <summary>
    /// 配置Entry控件的键盘处理
    /// </summary>
    private void ConfigureEntryKeyboardHandling(Entry entry)
    {
        if (entry == null) return;

        try
        {
            // 确保Entry可以接收焦点
            // IsTabStop在MAUI中不可用，使用其他方式确保焦点

            // 处理焦点事件
            entry.Focused += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Entry {entry.StyleId ?? "Unknown"} 获得焦点");

                // Android平台特定处理
#if ANDROID
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        // 确保软键盘显示
                        if (entry.Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText androidEntry)
                        {
                            androidEntry.RequestFocus();

                            // 显示软键盘
                            var context = Platform.CurrentActivity ?? Android.App.Application.Context!;
                            var inputMethodManager = context.GetSystemService(Android.Content.Context.InputMethodService) as Android.Views.InputMethods.InputMethodManager;
                            inputMethodManager?.ShowSoftInput(androidEntry, Android.Views.InputMethods.ShowFlags.Implicit);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"EmployerView: Android键盘处理失败 - {ex.Message}");
                    }
                });
#endif
            };

            entry.Unfocused += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Entry {entry.StyleId ?? "Unknown"} 失去焦点");
            };

            // 处理文本变化事件
            entry.TextChanged += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Entry {entry.StyleId ?? "Unknown"} 文本变化: '{e.NewTextValue}'");
            };

            // 处理完成事件
            entry.Completed += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Entry {entry.StyleId ?? "Unknown"} 输入完成");

                // 移动到下一个控件
                MoveToNextEntry(entry);
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"EmployerView: 配置Entry键盘处理失败 - {ex.Message}");
        }
    }

    /// <summary>
    /// 配置Editor控件的键盘处理
    /// </summary>
    private void ConfigureEditorKeyboardHandling(Editor editor)
    {
        if (editor == null) return;

        try
        {
            // IsTabStop在MAUI中不可用

            editor.Focused += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Editor {editor.StyleId ?? "Unknown"} 获得焦点");

#if ANDROID
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        if (editor.Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText androidEditor)
                        {
                            androidEditor.RequestFocus();

                            var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                            var inputMethodManager = context.GetSystemService(Android.Content.Context.InputMethodService) as Android.Views.InputMethods.InputMethodManager;
                            inputMethodManager?.ShowSoftInput(androidEditor, Android.Views.InputMethods.ShowFlags.Implicit);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"EmployerView: Android Editor键盘处理失败 - {ex.Message}");
                    }
                });
#endif
            };

            editor.TextChanged += (s, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"EmployerView: Editor {editor.StyleId ?? "Unknown"} 文本变化");
            };
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"EmployerView: 配置Editor键盘处理失败 - {ex.Message}");
        }
    }

    /// <summary>
    /// 移动到下一个Entry控件
    /// </summary>
    private void MoveToNextEntry(Entry currentEntry)
    {
        try
        {
            Entry nextEntry = currentEntry switch
            {
                var e when e == NameEntry => ContactInfoEntry,
                var e when e == ContactInfoEntry => WorkLocationEntry,
                var e when e == WorkLocationEntry => HourlyRateEntry,
                var e when e == HourlyRateEntry => OvertimeMultiplierEntry,
                var e when e == OvertimeMultiplierEntry => PaymentCycleDaysEntry,
                var e when e == PaymentCycleDaysEntry => null, // 最后一个Entry，移动到Editor
                _ => null
            };

            if (nextEntry != null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    nextEntry.Focus();
                });
            }
            else if (currentEntry == PaymentCycleDaysEntry)
            {
                // 移动到备注Editor
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    NotesEditor?.Focus();
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"EmployerView: 移动到下一个Entry失败 - {ex.Message}");
        }
    }
}
