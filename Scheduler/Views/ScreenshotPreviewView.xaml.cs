// 引入视图模型命名空间 / Import view model namespace
using Scheduler.ViewModels;

namespace Scheduler.Views;

/// <summary>
/// 截图预览悬浮框视图 / Screenshot Preview Modal View
/// 显示截图预览、存储位置选择和用户交互选项
/// Shows screenshot preview, storage location selection and user interaction options
/// </summary>
public partial class ScreenshotPreviewView : ContentPage
{
    /// <summary>
    /// 构造函数 / Constructor
    /// </summary>
    /// <param name="viewModel">截图预览视图模型 / Screenshot preview view model</param>
    public ScreenshotPreviewView(ScreenshotPreviewViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /// <summary>
    /// 页面出现时的处理 / Handle page appearing
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        System.Diagnostics.Debug.WriteLine("ScreenshotPreviewView: 页面已显示");
    }

    /// <summary>
    /// 页面消失时的处理 / Handle page disappearing
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        System.Diagnostics.Debug.WriteLine("ScreenshotPreviewView: 页面已隐藏");
    }
}
