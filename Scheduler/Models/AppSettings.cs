using SQLite;
using DataAnnotations = System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// 应用设置模型
    /// </summary>
    [Table("AppSettings")]
    public class AppSettings
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// 设置键名
        /// </summary>
        [DataAnnotations.Required, SQLite.MaxLength(100)]
        [Unique]
        public string Key { get; set; } = string.Empty;

        /// <summary>
        /// 设置值
        /// </summary>
        [SQLite.MaxLength(1000)]
        public string? Value { get; set; }

        /// <summary>
        /// 设置类型（String, Boolean, Integer, Decimal, DateTime）
        /// </summary>
        [SQLite.MaxLength(20)]
        public string ValueType { get; set; } = "String";

        /// <summary>
        /// 设置描述
        /// </summary>
        [SQLite.MaxLength(200)]
        public string? Description { get; set; }

        /// <summary>
        /// 是否为用户设置（否则为系统设置）
        /// </summary>
        public bool IsUserSetting { get; set; } = true;

        /// <summary>
        /// 用户ID（如果是用户设置）
        /// </summary>
        public int? UserId { get; set; }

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
