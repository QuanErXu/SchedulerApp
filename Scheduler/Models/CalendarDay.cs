using System.Collections.ObjectModel;

namespace Scheduler.Models
{
    /// <summary>
    /// Represents a day in the calendar with its shifts
    /// </summary>
    public class CalendarDay
    {
        public DateTime Date { get; set; }
        public ObservableCollection<Shift> Shifts { get; set; } = new();
        public bool IsCurrentMonth { get; set; }
        public bool IsToday => Date.Date == DateTime.Today;
        public bool HasShifts => Shifts.Count > 0;
        public bool HasConflicts { get; set; }
        
        public string DayNumber => Date.Day.ToString();
        
        public CalendarDay(DateTime date, bool isCurrentMonth = true)
        {
            Date = date;
            IsCurrentMonth = isCurrentMonth;
        }
    }
}
