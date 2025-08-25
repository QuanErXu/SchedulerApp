using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 截图功能测试页面 / Screenshot Feature Test Page
/// </summary>
public partial class ScreenshotTestView : ContentPage
{
    /// <summary>
    /// 构造函数 / Constructor
    /// </summary>
    /// <param name="viewModel">视图模型 / View model</param>
    public ScreenshotTestView(ScreenshotTestViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
