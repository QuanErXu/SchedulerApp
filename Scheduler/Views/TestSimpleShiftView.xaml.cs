namespace Scheduler.Views;

public partial class TestSimpleShiftView : ContentPage
{
    public TestSimpleShiftView()
    {
        System.Diagnostics.Debug.WriteLine("🧪 TestSimpleShiftView: 开始构造");
        InitializeComponent();
        System.Diagnostics.Debug.WriteLine("✅ TestSimpleShiftView: 页面创建成功");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        System.Diagnostics.Debug.WriteLine("✅ TestSimpleShiftView: 页面显示成功 - 基础导航功能正常");
    }

    private async void OnOpenFullPageClicked(object sender, EventArgs e)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("🔄 TestSimpleShiftView: 尝试导航到完整的 SimpleShift 页面");
            await Shell.Current.GoToAsync("SimpleShift");
            System.Diagnostics.Debug.WriteLine("✅ TestSimpleShiftView: 导航到完整页面成功");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"❌ TestSimpleShiftView: 导航失败 - {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"   异常类型: {ex.GetType().Name}");
            await DisplayAlert("导航错误", $"无法打开完整页面:\n{ex.Message}", "确定");
        }
    }

    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine("🔙 TestSimpleShiftView: 返回主页");
        await Shell.Current.GoToAsync("..");
    }
}
