using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scheduler.Models;
using Scheduler.Services;
using System.Collections.ObjectModel;
using System.Globalization;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// Calendar page ViewModel - manages calendar views and shift scheduling
    /// </summary>
    public partial class CalendarViewModel : BaseViewModel
    {
        private readonly DatabaseService _databaseService;

        public CalendarViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "Calendar";
            
            // Initialize collections
            CalendarDays = new ObservableCollection<CalendarDay>();
            WeekShifts = new ObservableCollection<Shift>();
            DayTimeline = new ObservableCollection<TimelineItem>();
            Employers = new ObservableCollection<Employer>();
            Conflicts = new ObservableCollection<ShiftConflict>();
            
            // Set initial date and view mode
            CurrentDate = DateTime.Today;
            ViewMode = CalendarViewMode.Month;
            
            // Initialize display properties
            UpdateDisplayProperties();
        }

        #region Properties

        [ObservableProperty]
        private CalendarViewMode viewMode;

        [ObservableProperty]
        private DateTime currentDate;

        [ObservableProperty]
        private string displayTitle = string.Empty;

        [ObservableProperty]
        private ObservableCollection<CalendarDay> calendarDays;

        [ObservableProperty]
        private ObservableCollection<Shift> weekShifts;

        [ObservableProperty]
        private ObservableCollection<TimelineItem> dayTimeline;

        [ObservableProperty]
        private ObservableCollection<Employer> employers;

        [ObservableProperty]
        private ObservableCollection<ShiftConflict> conflicts;

        [ObservableProperty]
        private int conflictCount;

        [ObservableProperty]
        private bool isWeekView;

        [ObservableProperty]
        private bool isDayView;

        [ObservableProperty]
        private bool isMonthView = true;

        [ObservableProperty]
        private Employer? selectedEmployerFilter;

        #endregion

        #region Commands

        [RelayCommand]
        private async Task LoadDataAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // Load employers
                var employers = await _databaseService.GetEmployersAsync();
                Employers.Clear();
                foreach (var employer in employers)
                {
                    Employers.Add(employer);
                }

                // Load shifts based on current view mode
                switch (ViewMode)
                {
                    case CalendarViewMode.Month:
                        await LoadMonthDataAsync();
                        break;
                    case CalendarViewMode.Week:
                        await LoadWeekDataAsync();
                        break;
                    case CalendarViewMode.Day:
                        await LoadDayDataAsync();
                        break;
                }

                // Detect conflicts
                await DetectConflictsAsync();
            });
        }

        [RelayCommand]
        private async Task SwitchViewModeAsync()
        {
            // Cycle through Month -> Week -> Day -> Month
            ViewMode = ViewMode switch
            {
                CalendarViewMode.Month => CalendarViewMode.Week,
                CalendarViewMode.Week => CalendarViewMode.Day,
                CalendarViewMode.Day => CalendarViewMode.Month,
                _ => CalendarViewMode.Month
            };

            IsMonthView = ViewMode == CalendarViewMode.Month;
            IsWeekView = ViewMode == CalendarViewMode.Week;
            IsDayView = ViewMode == CalendarViewMode.Day;

            UpdateDisplayProperties();
            await LoadDataAsync();
        }

        [RelayCommand]
        private async Task NavigatePreviousAsync()
        {
            CurrentDate = ViewMode switch
            {
                CalendarViewMode.Month => CurrentDate.AddMonths(-1),
                CalendarViewMode.Week => CurrentDate.AddDays(-7),
                CalendarViewMode.Day => CurrentDate.AddDays(-1),
                _ => CurrentDate.AddDays(-1)
            };

            UpdateDisplayProperties();
            await LoadDataAsync();
        }

        [RelayCommand]
        private async Task NavigateNextAsync()
        {
            CurrentDate = ViewMode switch
            {
                CalendarViewMode.Month => CurrentDate.AddMonths(1),
                CalendarViewMode.Week => CurrentDate.AddDays(7),
                CalendarViewMode.Day => CurrentDate.AddDays(1),
                _ => CurrentDate.AddDays(1)
            };

            UpdateDisplayProperties();
            await LoadDataAsync();
        }

        [RelayCommand]
        private async Task GoToTodayAsync()
        {
            CurrentDate = DateTime.Today;
            UpdateDisplayProperties();
            await LoadDataAsync();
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
        private async Task AddEmployerAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Navigate to Add Employer page or show dialog
                await ShowSuccessAsync("Add Employer feature coming soon!");
            });
        }

        [RelayCommand]
        private async Task EditShiftAsync(Shift shift)
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Navigate to Edit Shift page or show dialog
                await ShowSuccessAsync($"Edit shift: {shift.Description}");
            });
        }

        [RelayCommand]
        private async Task DeleteShiftAsync(Shift shift)
        {
            var confirmed = await ShowConfirmAsync(
                $"Are you sure you want to delete the shift '{shift.Description}'?",
                "Delete Shift",
                "Delete",
                "Cancel");

            if (confirmed)
            {
                await SafeExecuteAsync(async () =>
                {
                    await _databaseService.DeleteShiftAsync(shift);
                    await LoadDataAsync();
                    await ShowSuccessAsync("Shift deleted successfully");
                });
            }
        }

        [RelayCommand]
        private async Task FilterByEmployerAsync(Employer? employer)
        {
            SelectedEmployerFilter = employer;
            await LoadDataAsync();
        }

        [RelayCommand]
        private async Task ResolveConflictAsync(ShiftConflict conflict)
        {
            await SafeExecuteAsync(async () =>
            {
                // TODO: Implement conflict resolution dialog
                await ShowSuccessAsync("Conflict resolution feature coming soon!");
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

        private async Task LoadMonthDataAsync()
        {
            var startOfMonth = new DateTime(CurrentDate.Year, CurrentDate.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            
            // Get first day of calendar (might be from previous month)
            var startOfCalendar = startOfMonth.AddDays(-(int)startOfMonth.DayOfWeek);
            var endOfCalendar = endOfMonth.AddDays(6 - (int)endOfMonth.DayOfWeek);

            // Load shifts for the entire calendar period
            var shifts = await _databaseService.GetShiftsAsync(startOfCalendar, endOfCalendar);
            
            // Filter by employer if selected
            if (SelectedEmployerFilter != null)
            {
                shifts = shifts.Where(s => s.EmployerId == SelectedEmployerFilter.Id).ToList();
            }

            // Create calendar days
            CalendarDays.Clear();
            var currentDay = startOfCalendar;
            
            while (currentDay <= endOfCalendar)
            {
                var calendarDay = new CalendarDay(currentDay, currentDay.Month == CurrentDate.Month);
                
                // Add shifts for this day
                var dayShifts = shifts.Where(s => s.StartTime.Date == currentDay.Date).ToList();
                foreach (var shift in dayShifts)
                {
                    calendarDay.Shifts.Add(shift);
                }
                
                CalendarDays.Add(calendarDay);
                currentDay = currentDay.AddDays(1);
            }
        }

        private async Task LoadWeekDataAsync()
        {
            // Get start of week (Sunday)
            var startOfWeek = CurrentDate.AddDays(-(int)CurrentDate.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);

            // Load shifts for the week
            var shifts = await _databaseService.GetShiftsAsync(startOfWeek, endOfWeek.AddDays(1));

            // Filter by employer if selected
            if (SelectedEmployerFilter != null)
            {
                shifts = shifts.Where(s => s.EmployerId == SelectedEmployerFilter.Id).ToList();
            }

            WeekShifts.Clear();
            foreach (var shift in shifts.OrderBy(s => s.StartTime))
            {
                WeekShifts.Add(shift);
            }
        }

        private async Task LoadDayDataAsync()
        {
            // Load shifts for the current day
            var dayStart = CurrentDate.Date;
            var dayEnd = dayStart.AddDays(1);

            var shifts = await _databaseService.GetShiftsAsync(dayStart, dayEnd);

            // Filter by employer if selected
            if (SelectedEmployerFilter != null)
            {
                shifts = shifts.Where(s => s.EmployerId == SelectedEmployerFilter.Id).ToList();
            }

            // Create 24-hour timeline
            DayTimeline.Clear();
            for (int hour = 0; hour < 24; hour++)
            {
                var timelineItem = new TimelineItem(hour);

                // Add shifts that start in this hour
                var hourShifts = shifts.Where(s => s.StartTime.Hour == hour).ToList();
                foreach (var shift in hourShifts)
                {
                    timelineItem.Shifts.Add(shift);
                }

                DayTimeline.Add(timelineItem);
            }
        }

        private async Task DetectConflictsAsync()
        {
            Conflicts.Clear();
            
            var allShifts = ViewMode == CalendarViewMode.Month 
                ? CalendarDays.SelectMany(d => d.Shifts).ToList()
                : WeekShifts.ToList();

            var conflicts = new List<ShiftConflict>();
            
            for (int i = 0; i < allShifts.Count; i++)
            {
                for (int j = i + 1; j < allShifts.Count; j++)
                {
                    var shift1 = allShifts[i];
                    var shift2 = allShifts[j];
                    
                    if (shift1.ConflictsWith(shift2))
                    {
                        var conflict = new ShiftConflict
                        {
                            ConflictingShifts = new List<Shift> { shift1, shift2 },
                            OverlapStart = shift1.StartTime > shift2.StartTime ? shift1.StartTime : shift2.StartTime,
                            OverlapEnd = shift1.EndTime < shift2.EndTime ? shift1.EndTime : shift2.EndTime
                        };
                        conflict.GenerateDescription();
                        conflicts.Add(conflict);
                    }
                }
            }

            foreach (var conflict in conflicts)
            {
                Conflicts.Add(conflict);
            }

            ConflictCount = Conflicts.Count;
            
            // Mark calendar days with conflicts
            if (ViewMode == CalendarViewMode.Month)
            {
                foreach (var day in CalendarDays)
                {
                    day.HasConflicts = conflicts.Any(c => 
                        c.ConflictingShifts.Any(s => s.StartTime.Date == day.Date.Date));
                }
            }
        }

        private void UpdateDisplayProperties()
        {
            DisplayTitle = ViewMode switch
            {
                CalendarViewMode.Month => CurrentDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture),
                CalendarViewMode.Week => GetWeekDisplayTitle(),
                CalendarViewMode.Day => CurrentDate.ToString("dddd, MMMM dd, yyyy", CultureInfo.InvariantCulture),
                _ => CurrentDate.ToString("MMMM yyyy", CultureInfo.InvariantCulture)
            };
        }

        private string GetWeekDisplayTitle()
        {
            var startOfWeek = CurrentDate.AddDays(-(int)CurrentDate.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);
            return $"{startOfWeek:MMM dd} - {endOfWeek:MMM dd, yyyy}";
        }

        #endregion

        /// <summary>
        /// Called when page appears
        /// </summary>
        public async Task OnAppearingAsync()
        {
            await LoadDataAsync();
        }
    }
}
