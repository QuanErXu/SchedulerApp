using Scheduler.ViewModels;

namespace Scheduler.Views;

public partial class SimpleShiftViewSimple : ContentPage
{
    private readonly SimpleShiftViewModel _viewModel;

    public SimpleShiftViewSimple(SimpleShiftViewModel viewModel)
    {
        System.Diagnostics.Debug.WriteLine("SimpleShiftViewSimple: 开始构造");
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
        System.Diagnostics.Debug.WriteLine("SimpleShiftViewSimple: 构造完成");
    }

    protected override async void OnAppearing()
    {
        System.Diagnostics.Debug.WriteLine("SimpleShiftViewSimple: OnAppearing 开始");
        base.OnAppearing();
        try
        {
            await _viewModel.InitializeAsync();
            System.Diagnostics.Debug.WriteLine("SimpleShiftViewSimple: OnAppearing 完成");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SimpleShiftViewSimple: OnAppearing 失败 - {ex.Message}");
        }
    }
}
