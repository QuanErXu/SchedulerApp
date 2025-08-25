// 引入视图模型命名空间 / Import view model namespace
using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 班次管理视图 / Shift Management View
/// 用于创建、编辑和管理工作班次的综合管理页面
/// Comprehensive management page for creating, editing and managing work shifts
/// </summary>
public partial class ShiftManagementView : ContentPage, IQueryAttributable
{
    // 班次管理视图模型实例 / Shift management view model instance
    private readonly ShiftManagementViewModel _viewModel;

    /// <summary>
    /// 构造函数 / Constructor
    /// 初始化班次管理视图并配置数据绑定 / Initialize shift management view and configure data binding
    /// </summary>
    /// <param name="viewModel">班次管理视图模型 / Shift management view model</param>
    public ShiftManagementView(ShiftManagementViewModel viewModel)
    {
        // 初始化XAML组件 / Initialize XAML components
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    /// <summary>
    /// 页面出现时的处理 / Handle page appearing
    /// 初始化班次数据和雇主列表 / Initialize shift data and employer list
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // 初始化视图模型数据 / Initialize view model data
            await _viewModel.InitializeAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ShiftManagementView OnAppearing 错误 / Error: {ex.Message}");
            // 显示错误提示给用户 / Show error message to user
            await DisplayAlert("错误 / Error", "加载数据失败，请重试 / Failed to load data, please try again", "确定 / OK");
        }
    }

    /// <summary>
    /// 应用查询参数 / Apply query attributes
    /// 处理来自导航的参数，如选中的日期、时间等
    /// Handle parameters from navigation, such as selected date, time, etc.
    /// </summary>
    /// <param name="query">查询参数字典 / Query parameters dictionary</param>
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 接收到查询参数，共 {query.Count} 个");

            // 处理选中的日期参数 / Handle selected date parameter
            if (query.TryGetValue("selectedDate", out var selectedDateObj) && selectedDateObj is string selectedDateStr)
            {
                System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 接收到选中日期参数: {selectedDateStr}");

                if (DateTime.TryParse(selectedDateStr, out var selectedDate))
                {
                    // 将参数传递给视图模型 / Pass parameters to view model
                    _viewModel.ApplyNavigationParameters(selectedDate);
                    System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 成功设置选中日期: {selectedDate:yyyy-MM-dd}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 无法解析日期参数: {selectedDateStr}");
                }
            }

            // 处理其他可能的参数 / Handle other possible parameters
            if (query.TryGetValue("selectedTime", out var selectedTimeObj) && selectedTimeObj is string selectedTimeStr)
            {
                System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 接收到选中时间参数: {selectedTimeStr}");

                if (TimeSpan.TryParse(selectedTimeStr, out var selectedTime))
                {
                    _viewModel.ApplyNavigationParameters(null, selectedTime);
                    System.Diagnostics.Debug.WriteLine($"ShiftManagementView: 成功设置选中时间: {selectedTime}");
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ShiftManagementView ApplyQueryAttributes 错误: {ex.Message}");
        }
    }
}
