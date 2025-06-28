using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// 通知类型枚举
    /// </summary>
    public enum NotificationType
    {
        WorkReminder = 0,       // 工作提醒
        BreakReminder = 1,      // 休息提醒
        PaymentDue = 2,         // 支付到期
        ShiftConflict = 3,      // 班次冲突
        SystemUpdate = 4        // 系统更新
    }

    /// <summary>
    /// 通知状态枚举
    /// </summary>
    public enum NotificationStatus
    {
        Pending = 0,    // 待发送
        Sent = 1,       // 已发送
        Read = 2,       // 已读
        Dismissed = 3   // 已忽略
    }

    /// <summary>
    /// 通知记录模型
    /// </summary>
    [Table("NotificationRecords")]
    public class NotificationRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public int? UserId { get; set; }

        /// <summary>
        /// 通知类型
        /// </summary>
        [Indexed]
        public NotificationType Type { get; set; }

        /// <summary>
        /// 通知标题
        /// </summary>
        [DataAnnotations.Required, SQLite.MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// 通知内容
        /// </summary>
        [SQLite.MaxLength(1000)]
        public string? Message { get; set; }

        /// <summary>
        /// 通知状态
        /// </summary>
        [Indexed]
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

        /// <summary>
        /// 计划发送时间
        /// </summary>
        [Indexed]
        public DateTime? ScheduledAt { get; set; }

        /// <summary>
        /// 实际发送时间
        /// </summary>
        public DateTime? SentAt { get; set; }

        /// <summary>
        /// 阅读时间
        /// </summary>
        public DateTime? ReadAt { get; set; }

        /// <summary>
        /// 相关实体ID（如ShiftId、PaymentRecordId等）
        /// </summary>
        public int? RelatedEntityId { get; set; }

        /// <summary>
        /// 相关实体类型
        /// </summary>
        [SQLite.MaxLength(50)]
        public string? RelatedEntityType { get; set; }

        /// <summary>
        /// 附加数据（JSON格式）
        /// </summary>
        [SQLite.MaxLength(2000)]
        public string? AdditionalData { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
