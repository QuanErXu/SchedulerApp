using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 工资页面
/// </summary>
public partial class PayView : ContentPage
{
    public PayView(PayViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /// <summary>
    /// 页面出现时加载数据
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is PayViewModel viewModel)
        {
            await viewModel.LoadDataCommand.ExecuteAsync(null);
        }
    }
}