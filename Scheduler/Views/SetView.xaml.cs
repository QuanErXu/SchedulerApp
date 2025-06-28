using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 设置页面
/// </summary>
public partial class SetView : ContentPage
{
    public SetView(SetViewModel viewModel)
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

        if (BindingContext is SetViewModel viewModel)
        {
            // 设置页面通常不需要重新加载数据，因为设置是本地存储的
            // 但可以在这里添加任何需要的初始化逻辑
        }
    }

    /// <summary>
    /// Log确认开关状态变化事件处理
    /// </summary>
    private async void OnLogConfirmationToggled(object sender, ToggledEventArgs e)
    {
        if (BindingContext is SetViewModel viewModel)
        {
            // 更新ViewModel中的属性
            viewModel.IsLogConfirmationEnabled = e.Value;

            // 保存设置到本地存储
            await viewModel.SaveLogConfirmationSettingAsync(e.Value);
        }
    }

    /// <summary>
    /// Pay确认开关状态变化事件处理
    /// </summary>
    private void OnPayConfirmationToggled(object sender, ToggledEventArgs e)
    {
        if (BindingContext is SetViewModel viewModel)
        {
            viewModel.IsPayConfirmationEnabled = e.Value;
        }
    }

    /// <summary>
    /// 工作提醒开关状态变化事件处理
    /// </summary>
    private void OnWorkReminderToggled(object sender, ToggledEventArgs e)
    {
        if (BindingContext is SetViewModel viewModel)
        {
            viewModel.IsWorkReminderEnabled = e.Value;
        }
    }

    /// <summary>
    /// 休息提醒开关状态变化事件处理
    /// </summary>
    private void OnBreakReminderToggled(object sender, ToggledEventArgs e)
    {
        if (BindingContext is SetViewModel viewModel)
        {
            viewModel.IsBreakReminderEnabled = e.Value;
        }
    }

    /// <summary>
    /// 工资确认提醒开关状态变化事件处理
    /// </summary>
    private void OnPaymentReminderToggled(object sender, ToggledEventArgs e)
    {
        if (BindingContext is SetViewModel viewModel)
        {
            viewModel.IsPaymentReminderEnabled = e.Value;
        }
    }
}