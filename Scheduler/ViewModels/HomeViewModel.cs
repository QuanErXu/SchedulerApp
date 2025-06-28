using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Scheduler.Models;
using Scheduler.Services;
using System.Collections.ObjectModel;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// Home page ViewModel - displays today's work overview and quick actions
    /// </summary>
    public partial class HomeViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        public HomeViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Dashboard";
            TodayShifts = new ObservableCollection<Shift>();
            UpcomingShifts = new ObservableCollection<Shift>();

            // 监听属性变化以更新Mark按钮可见性
            PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(IsLogConfirmationEnabled))
                {
                    OnPropertyChanged(nameof(IsMarkButtonVisible));
                }
            };

            // 注册消息监听，接收设置变化通知
            WeakReferenceMessenger.Default.Register<LogConfirmationSettingChangedMessage>(this, (r, m) =>
            {
                IsLogConfirmationEnabled = m.IsEnabled;
            });
        }

        #region Properties

        [ObservableProperty]
        private ObservableCollection<Shift> todayShifts;

        [ObservableProperty]
        private ObservableCollection<Shift> upcomingShifts;

        [ObservableProperty]
        private Shift? currentShift;

        [ObservableProperty]
        private string todayEarnings = "$0.00";

        [ObservableProperty]
        private string weeklyEarnings = "$0.00";

        [ObservableProperty]
        private string monthlyEarnings = "$0.00";

        [ObservableProperty]
        private int todayHours;

        [ObservableProperty]
        private int weeklyHours;

        [ObservableProperty]
        private string currentTime = DateTime.Now.ToString("HH:mm");

        [ObservableProperty]
        private string currentDate = DateTime.Now.ToString("yyyy年MM月dd日 dddd");

        [ObservableProperty]
        private bool hasActiveShift;

        /// <summary>
        /// Log确认功能是否启用（与SetView联动）
        /// </summary>
        [ObservableProperty]
        private bool isLogConfirmationEnabled = true;

        /// <summary>
        /// Mark按钮是否可见（基于Log确认设置）
        /// </summary>
        public bool IsMarkButtonVisible => IsLogConfirmationEnabled;

        #endregion

        #region Commands

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // Load today's shifts
                var todayShifts = await _databaseService.GetTodayShiftsAsync();
                TodayShifts.Clear();
                foreach (var shift in todayShifts)
                {
                    TodayShifts.Add(shift);
                }

                // Check if there's currently an active shift
                CurrentShift = TodayShifts.FirstOrDefault(s => s.Status == ShiftStatus.InProgress);
                HasActiveShift = CurrentShift != null;

                // Load upcoming shifts (next 3 days)
                var upcoming = await _databaseService.GetShiftsAsync(
                    DateTime.Today.AddDays(1),
                    DateTime.Today.AddDays(3));
                UpcomingShifts.Clear();
                foreach (var shift in upcoming.Take(5))
                {
                    UpcomingShifts.Add(shift);
                }

                // Calculate earnings statistics
                await CalculateEarningsAsync();
            });
        }

        [RelayCommand]
        private async Task AddShiftAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Navigate to Add Shift page or show dialog
                await ShowSuccessAsync("Add Shift feature coming soon!");
            });
        }

        [RelayCommand]
        private async Task ManageEmployersAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                System.Diagnostics.Debug.WriteLine("HomeViewModel: 开始导航到EmployerView");
                await Shell.Current.GoToAsync("EmployerView");
                System.Diagnostics.Debug.WriteLine("HomeViewModel: 导航到EmployerView完成");
            });
        }

        [RelayCommand]
        private async Task ViewTodayAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Navigate to detailed today's shifts view
                await ShowSuccessAsync("View Today feature coming soon!");
            });
        }

        [RelayCommand]
        private async Task QuickScheduleAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Show quick scheduling interface
                await ShowSuccessAsync("Quick Schedule feature coming soon!");
            });
        }

        [RelayCommand]
        private async Task NavigateToCalendarAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                await Shell.Current.GoToAsync("//Calendar");
            });
        }

        [RelayCommand]
        private async Task NavigateToWorkLogAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                await Shell.Current.GoToAsync("//Log");
            });
        }

        [RelayCommand]
        private async Task NavigateToPayrollAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                await Shell.Current.GoToAsync("//Pay");
            });
        }

        [RelayCommand]
        private async Task StartShiftAsync(Shift shift)
        {
            await SafeExecuteAsync(async () =>
            {
                shift.Status = ShiftStatus.InProgress;
                await _databaseService.SaveShiftAsync(shift);
                await LoadDataAsync();
            });
        }

        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadDataAsync();
            IsRefreshing = false;
        }

        #endregion

        #region Private Methods

        private async Task CalculateEarningsAsync()
        {
            try
            {
                var today = DateTime.Today;
                var weekStart = today.AddDays(-(int)today.DayOfWeek);
                var monthStart = new DateTime(today.Year, today.Month, 1);

                // TODO: Implement actual earnings calculation logic
                // Using mock data for now
                TodayEarnings = "$128.50";
                WeeklyEarnings = "$856.30";
                MonthlyEarnings = "$3,245.80";

                // Calculate work hours
                TodayHours = TodayShifts.Sum(s => (int)s.DurationHours);
                WeeklyHours = TodayHours * 5; // Mock data
            }
            catch (Exception ex)
            {
                // Log error but don't show to user
                System.Diagnostics.Debug.WriteLine($"Error calculating earnings: {ex.Message}");
            }
        }

        #endregion

        /// <summary>
        /// Called when page appears
        /// </summary>
        public async Task OnAppearingAsync()
        {
            await LoadDataAsync();
            await LoadLogConfirmationSettingAsync();

            // Start timer to update time
            Application.Current?.Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                CurrentTime = DateTime.Now.ToString("HH:mm");
                return true;
            });
        }

        /// <summary>
        /// 从本地存储加载Log确认设置
        /// </summary>
        private async Task LoadLogConfirmationSettingAsync()
        {
            try
            {
                var setting = await SecureStorage.GetAsync("LogConfirmationEnabled");
                IsLogConfirmationEnabled = bool.Parse(setting ?? "true");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading log confirmation setting: {ex.Message}");
                IsLogConfirmationEnabled = true; // 默认启用
            }
        }
    }
}
