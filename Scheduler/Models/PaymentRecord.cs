using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// Payment status enumeration
    /// </summary>
    public enum PaymentStatus
    {
        Pending = 0,    // Pending payment
        Paid = 1,       // Paid
        Overdue = 2     // Overdue
    }

    /// <summary>
    /// Payment record model
    /// </summary>
    [Table("PaymentRecords")]
    public class PaymentRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [DataAnnotations.Required]
        [Indexed]
        public int EmployerId { get; set; }

        /// <summary>
        /// Payment period start date
        /// </summary>
        [DataAnnotations.Required]
        public DateTime PeriodStart { get; set; }

        /// <summary>
        /// Payment period end date
        /// </summary>
        [DataAnnotations.Required]
        public DateTime PeriodEnd { get; set; }

        /// <summary>
        /// Total work hours
        /// </summary>
        public double TotalHours { get; set; }

        /// <summary>
        /// Regular work hours
        /// </summary>
        public double RegularHours { get; set; }

        /// <summary>
        /// Overtime hours
        /// </summary>
        public double OvertimeHours { get; set; }

        /// <summary>
        /// Base salary amount
        /// </summary>
        public decimal BaseAmount { get; set; }

        /// <summary>
        /// Overtime pay amount
        /// </summary>
        public decimal OvertimeAmount { get; set; }

        /// <summary>
        /// Bonus amount
        /// </summary>
        public decimal BonusAmount { get; set; } = 0;

        /// <summary>
        /// Deduction amount
        /// </summary>
        public decimal DeductionAmount { get; set; } = 0;

        /// <summary>
        /// Total amount
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Payment status
        /// </summary>
        [Indexed]
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        /// <summary>
        /// Expected payment date
        /// </summary>
        public DateTime? ExpectedPaymentDate { get; set; }

        /// <summary>
        /// Actual payment date
        /// </summary>
        public DateTime? ActualPaymentDate { get; set; }

        /// <summary>
        /// Payment method
        /// </summary>
        [SQLite.MaxLength(50)]
        public string? PaymentMethod { get; set; }

        /// <summary>
        /// Notes
        /// </summary>
        [SQLite.MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// Creation timestamp
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Last update timestamp
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// Whether payment is overdue
        /// </summary>
        [Ignore]
        public bool IsOverdue
        {
            get
            {
                if (!ExpectedPaymentDate.HasValue || Status == PaymentStatus.Paid)
                    return false;
                return DateTime.Now > ExpectedPaymentDate.Value;
            }
        }

        /// <summary>
        /// Number of overdue days
        /// </summary>
        [Ignore]
        public int OverdueDays
        {
            get
            {
                if (!IsOverdue) return 0;
                return (DateTime.Now - ExpectedPaymentDate!.Value).Days;
            }
        }
    }
}
