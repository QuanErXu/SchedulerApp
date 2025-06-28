using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 所有雇主列表页面
/// </summary>
public partial class AllEmployer : ContentPage
{
    private readonly AllEmployerViewModel _viewModel;

    public AllEmployer(AllEmployerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;

        // 配置搜索Entry的键盘处理
        ConfigureSearchKeyboardHandling();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.InitializeAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        // 清理选择状态
        _viewModel.SelectedEmployer = null;
    }

    /// <summary>
    /// 配置搜索Entry的键盘处理
    /// </summary>
    private void ConfigureSearchKeyboardHandling()
    {
        try
        {
            if (SearchEntry != null)
            {
                // IsTabStop在MAUI中不可用

                SearchEntry.Focused += (s, e) =>
                {
                    System.Diagnostics.Debug.WriteLine("AllEmployer: 搜索Entry获得焦点");

#if ANDROID
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        try
                        {
                            if (SearchEntry.Handler?.PlatformView is AndroidX.AppCompat.Widget.AppCompatEditText androidEntry)
                            {
                                androidEntry.RequestFocus();

                                var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                                var inputMethodManager = context.GetSystemService(Android.Content.Context.InputMethodService) as Android.Views.InputMethods.InputMethodManager;
                                inputMethodManager?.ShowSoftInput(androidEntry, Android.Views.InputMethods.ShowFlags.Implicit);
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"AllEmployer: Android搜索键盘处理失败 - {ex.Message}");
                        }
                    });
#endif
                };

                SearchEntry.TextChanged += (s, e) =>
                {
                    System.Diagnostics.Debug.WriteLine($"AllEmployer: 搜索文本变化: '{e.NewTextValue}'");
                };

                SearchEntry.Completed += (s, e) =>
                {
                    System.Diagnostics.Debug.WriteLine("AllEmployer: 搜索完成");
                    SearchEntry.Unfocus();
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"AllEmployer: 配置搜索键盘处理失败 - {ex.Message}");
        }
    }
}
