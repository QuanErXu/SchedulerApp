using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// 用户信息模型
    /// </summary>
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        [DataAnnotations.Required, SQLite.MaxLength(50)]
        [Unique]
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// 邮箱地址
        /// </summary>
        [SQLite.MaxLength(100)]
        [Indexed]
        public string? Email { get; set; }

        /// <summary>
        /// 显示名称
        /// </summary>
        [SQLite.MaxLength(100)]
        public string? DisplayName { get; set; }

        /// <summary>
        /// 头像URL
        /// </summary>
        [SQLite.MaxLength(500)]
        public string? AvatarUrl { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [SQLite.MaxLength(20)]
        public string? PhoneNumber { get; set; }

        /// <summary>
        /// 时区设置
        /// </summary>
        [SQLite.MaxLength(50)]
        public string TimeZone { get; set; } = "Australia/Sydney";

        /// <summary>
        /// 语言设置
        /// </summary>
        [SQLite.MaxLength(10)]
        public string Language { get; set; } = "en";

        /// <summary>
        /// 是否启用24小时制
        /// </summary>
        public bool Is24HourFormat { get; set; } = true;

        /// <summary>
        /// 是否激活
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 最后登录时间
        /// </summary>
        public DateTime? LastLoginAt { get; set; }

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
