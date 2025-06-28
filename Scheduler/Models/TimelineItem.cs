namespace Scheduler.Models
{
    /// <summary>
    /// Represents an hour slot in the day timeline
    /// </summary>
    public class TimelineItem
    {
        public int Hour { get; set; }
        public string TimeLabel { get; set; } = string.Empty;
        public List<Shift> Shifts { get; set; } = new();
        public bool IsCurrentHour { get; set; }
        public bool HasShifts => Shifts.Count > 0;

        public TimelineItem(int hour)
        {
            Hour = hour;
            TimeLabel = hour == 0 ? "12 AM" : 
                       hour < 12 ? $"{hour} AM" : 
                       hour == 12 ? "12 PM" : 
                       $"{hour - 12} PM";
            IsCurrentHour = DateTime.Now.Hour == hour;
        }
    }
}
