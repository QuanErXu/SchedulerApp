using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// 操作类型枚举
    /// </summary>
    public enum AuditAction
    {
        Create = 0,     // 创建
        Update = 1,     // 更新
        Delete = 2,     // 删除
        Login = 3,      // 登录
        Logout = 4,     // 登出
        ClockIn = 5,    // 打卡上班
        ClockOut = 6,   // 打卡下班
        Payment = 7     // 支付确认
    }

    /// <summary>
    /// 审计日志模型
    /// </summary>
    [Table("AuditLogs")]
    public class AuditLog
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [Indexed]
        public int? UserId { get; set; }

        /// <summary>
        /// 操作类型
        /// </summary>
        [Indexed]
        public AuditAction Action { get; set; }

        /// <summary>
        /// 实体类型
        /// </summary>
        [SQLite.MaxLength(50)]
        [Indexed]
        public string? EntityType { get; set; }

        /// <summary>
        /// 实体ID
        /// </summary>
        [Indexed]
        public int? EntityId { get; set; }

        /// <summary>
        /// 操作描述
        /// </summary>
        [SQLite.MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>
        /// 变更前数据（JSON格式）
        /// </summary>
        [SQLite.MaxLength(5000)]
        public string? OldValues { get; set; }

        /// <summary>
        /// 变更后数据（JSON格式）
        /// </summary>
        [SQLite.MaxLength(5000)]
        public string? NewValues { get; set; }

        /// <summary>
        /// IP地址
        /// </summary>
        [SQLite.MaxLength(45)]
        public string? IpAddress { get; set; }

        /// <summary>
        /// 用户代理
        /// </summary>
        [SQLite.MaxLength(500)]
        public string? UserAgent { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [Indexed]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
