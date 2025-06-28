namespace Scheduler.Models
{
    /// <summary>
    /// Log确认设置变化消息
    /// </summary>
    public class LogConfirmationSettingChangedMessage
    {
        public bool IsEnabled { get; set; }

        public LogConfirmationSettingChangedMessage(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }
    }

    /// <summary>
    /// 雇主更新消息
    /// </summary>
    public class EmployerUpdatedMessage
    {
        public int EmployerId { get; set; }
        public string Action { get; set; } = string.Empty; // "Created", "Updated", "Deleted"
    }

    /// <summary>
    /// 支付记录更新消息
    /// </summary>
    public class PaymentRecordUpdatedMessage
    {
        public int PaymentRecordId { get; set; }
        public string Action { get; set; } = string.Empty; // "Created", "Updated", "Confirmed", "Cancelled"
    }

    /// <summary>
    /// 工作记录更新消息
    /// </summary>
    public class WorkRecordUpdatedMessage
    {
        public int WorkRecordId { get; set; }
        public string Action { get; set; } = string.Empty; // "Created", "Updated", "Deleted"
    }
}
