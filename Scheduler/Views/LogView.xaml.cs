using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 工作日志页面
/// </summary>
public partial class LogView : ContentPage
{
    private readonly LogViewModel _viewModel;

    public LogView(LogViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    /// <summary>
    /// 页面出现时加载数据
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.OnAppearingAsync();
    }
}