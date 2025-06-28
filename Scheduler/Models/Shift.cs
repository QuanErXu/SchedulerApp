using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// Shift status enumeration
    /// </summary>
    public enum ShiftStatus
    {
        Scheduled = 0,  // Scheduled
        InProgress = 1, // In Progress
        Completed = 2,  // Completed
        Cancelled = 3   // Cancelled
    }

    /// <summary>
    /// Recurrence type enumeration
    /// </summary>
    public enum RecurrenceType
    {
        None = 0,       // No recurrence
        Daily = 1,      // Daily
        Weekly = 2,     // Weekly
        Monthly = 3     // Monthly
    }

    /// <summary>
    /// Shift information model
    /// </summary>
    [Table("Shifts")]
    public class Shift
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [DataAnnotations.Required]
        [Indexed]
        public int EmployerId { get; set; }

        [DataAnnotations.Required]
        [Indexed]
        public DateTime StartTime { get; set; }

        [DataAnnotations.Required]
        public DateTime EndTime { get; set; }

        [SQLite.MaxLength(200)]
        public string? Location { get; set; }

        [SQLite.MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// Shift status
        /// </summary>
        [Indexed]
        public ShiftStatus Status { get; set; } = ShiftStatus.Scheduled;

        /// <summary>
        /// Recurrence type
        /// </summary>
        public RecurrenceType RecurrenceType { get; set; } = RecurrenceType.None;

        /// <summary>
        /// Recurrence interval (used with RecurrenceType)
        /// </summary>
        public int RecurrenceInterval { get; set; } = 1;

        /// <summary>
        /// Recurrence end date
        /// </summary>
        public DateTime? RecurrenceEndDate { get; set; }

        /// <summary>
        /// Estimated work hours
        /// </summary>
        public double EstimatedHours { get; set; }

        /// <summary>
        /// Reminder time in minutes
        /// </summary>
        public int ReminderMinutes { get; set; } = 30;

        /// <summary>
        /// Whether reminder is enabled
        /// </summary>
        public bool IsReminderEnabled { get; set; } = true;

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Calculate shift duration in hours
        /// </summary>
        [Ignore]
        public double DurationHours => (EndTime - StartTime).TotalHours;

        /// <summary>
        /// Check if this shift conflicts with another shift's time
        /// </summary>
        /// <param name="other">Other shift to check against</param>
        /// <returns>True if there is a time conflict</returns>
        public bool ConflictsWith(Shift other)
        {
            return StartTime < other.EndTime && EndTime > other.StartTime;
        }
    }
}
