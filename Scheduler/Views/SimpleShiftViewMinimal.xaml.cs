using Scheduler.ViewModels;

namespace Scheduler.Views;

public partial class SimpleShiftViewMinimal : ContentPage
{
    private readonly SimpleShiftViewModel _viewModel;

    public SimpleShiftViewMinimal(SimpleShiftViewModel viewModel)
    {
        System.Diagnostics.Debug.WriteLine("SimpleShiftViewMinimal: 开始构造");
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        System.Diagnostics.Debug.WriteLine("SimpleShiftViewMinimal: 构造完成");
    }

    protected override async void OnAppearing()
    {
        System.Diagnostics.Debug.WriteLine("📱 SimpleShiftViewMinimal: OnAppearing 开始");
        base.OnAppearing();
        try
        {
            // 设置状态消息
            _viewModel.StatusMessage = "页面加载中...";
            System.Diagnostics.Debug.WriteLine("📱 SimpleShiftViewMinimal: 开始初始化 ViewModel");

            await _viewModel.InitializeAsync();

            _viewModel.StatusMessage = $"页面加载完成，找到 {_viewModel.Employers.Count} 个雇主";
            System.Diagnostics.Debug.WriteLine($"✅ SimpleShiftViewMinimal: 页面加载完成，雇主数量: {_viewModel.Employers.Count}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ SimpleShiftViewMinimal: OnAppearing 失败 - {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"   异常类型: {ex.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"   堆栈跟踪: {ex.StackTrace}");
            _viewModel.StatusMessage = $"加载失败: {ex.Message}";
        }
    }
}
