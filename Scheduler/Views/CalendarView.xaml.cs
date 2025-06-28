using Scheduler.ViewModels;

namespace Scheduler.Views;

public partial class CalendarView : ContentPage
{
	private readonly CalendarViewModel _viewModel;

	public CalendarView(CalendarViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.OnAppearingAsync();
	}
}