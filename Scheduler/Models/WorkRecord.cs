using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// Work record model
    /// </summary>
    [Table("WorkRecords")]
    public class WorkRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [DataAnnotations.Required]
        [Indexed]
        public int ShiftId { get; set; }

        /// <summary>
        /// Clock-in time
        /// </summary>
        [Indexed]
        public DateTime? ClockInTime { get; set; }

        /// <summary>
        /// Clock-out time
        /// </summary>
        public DateTime? ClockOutTime { get; set; }

        /// <summary>
        /// Actual work hours
        /// </summary>
        public double? ActualHours { get; set; }

        /// <summary>
        /// Actual work location
        /// </summary>
        [SQLite.MaxLength(200)]
        public string? ActualLocation { get; set; }

        /// <summary>
        /// Work notes
        /// </summary>
        [SQLite.MaxLength(1000)]
        public string? Notes { get; set; }

        /// <summary>
        /// Tasks completed
        /// </summary>
        [SQLite.MaxLength(1000)]
        public string? TasksCompleted { get; set; }

        /// <summary>
        /// Work quality rating (1-5)
        /// </summary>
        public int? QualityRating { get; set; }

        /// <summary>
        /// Whether arrived on time
        /// </summary>
        public bool IsOnTime { get; set; } = true;

        /// <summary>
        /// Late arrival minutes
        /// </summary>
        public int LateMinutes { get; set; } = 0;

        /// <summary>
        /// Early departure minutes
        /// </summary>
        public int EarlyLeaveMinutes { get; set; } = 0;

        /// <summary>
        /// Break time in minutes
        /// </summary>
        public int BreakMinutes { get; set; } = 0;

        /// <summary>
        /// Overtime minutes
        /// </summary>
        public int OvertimeMinutes { get; set; } = 0;

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Calculate actual work hours based on clock times
        /// </summary>
        [Ignore]
        public double? CalculatedHours
        {
            get
            {
                if (ClockInTime.HasValue && ClockOutTime.HasValue)
                {
                    var totalMinutes = (ClockOutTime.Value - ClockInTime.Value).TotalMinutes;
                    var workMinutes = totalMinutes - BreakMinutes;
                    return Math.Max(0, workMinutes / 60.0);
                }
                return null;
            }
        }

        /// <summary>
        /// Get final work hours (prioritizes manual input, then calculated value)
        /// </summary>
        [Ignore]
        public double FinalHours => ActualHours ?? CalculatedHours ?? 0;

        /// <summary>
        /// Whether the work record is completed
        /// </summary>
        [Ignore]
        public bool IsCompleted => ClockOutTime.HasValue;
    }
}
