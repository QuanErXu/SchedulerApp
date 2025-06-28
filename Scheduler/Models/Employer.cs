using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// Employer information model
    /// </summary>
    [Table("Employers")]
    public class Employer
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [DataAnnotations.Required, SQLite.MaxLength(100)]
        [Indexed]
        public string Name { get; set; } = string.Empty;

        [SQLite.MaxLength(200)]
        public string? ContactInfo { get; set; }

        [DataAnnotations.Required]
        public decimal HourlyRate { get; set; }

        /// <summary>
        /// 加班费倍率（默认1.5倍）
        /// </summary>
        public decimal OvertimeMultiplier { get; set; } = 1.5m;

        /// <summary>
        /// Payment cycle in days
        /// </summary>
        public int PaymentCycleDays { get; set; } = 30;

        /// <summary>
        /// UI identifier color (hexadecimal)
        /// </summary>
        [SQLite.MaxLength(7)]
        public string Color { get; set; } = "#007ACC";

        /// <summary>
        /// Work location
        /// </summary>
        [SQLite.MaxLength(200)]
        public string? WorkLocation { get; set; }

        /// <summary>
        /// Notes and additional information
        /// </summary>
        [SQLite.MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// Whether the employer is active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
