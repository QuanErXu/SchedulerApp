using SQLite;
using System.ComponentModel.DataAnnotations;

namespace Scheduler.Models
{
    /// <summary>
    /// 地址信息模型 / Address Information Model
    /// 存储用户保存的地址信息，用于截图保存位置选择
    /// Stores user's saved address information for screenshot save location selection
    /// </summary>
    [Table("Addresses")]
    public class Address
    {
        /// <summary>
        /// 主键ID / Primary Key ID
        /// 自动递增的唯一标识符
        /// Auto-incrementing unique identifier
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// 地址名称 / Address Name
        /// 用户为地址设置的显示名称
        /// Display name set by user for the address
        /// </summary>
        [Required, MaxLength(100)]
        [Indexed]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// 详细地址 / Detailed Address
        /// 完整的地址信息
        /// Complete address information
        /// </summary>
        [Required, MaxLength(500)]
        public string DetailedAddress { get; set; } = string.Empty;

        /// <summary>
        /// 地址类型 / Address Type
        /// 地址的类型（如：家庭、工作、其他）
        /// Type of address (e.g., Home, Work, Other)
        /// </summary>
        [MaxLength(50)]
        public string? AddressType { get; set; }

        /// <summary>
        /// 是否为默认地址 / Is Default Address
        /// 标识是否为用户的默认地址
        /// Indicates if this is the user's default address
        /// </summary>
        public bool IsDefault { get; set; } = false;

        /// <summary>
        /// 是否激活 / Is Active
        /// 标识地址是否处于激活状态
        /// Indicates if the address is active
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// 创建时间 / Creation Time
        /// 地址记录的创建时间
        /// Creation time of the address record
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 更新时间 / Update Time
        /// 地址记录的最后更新时间
        /// Last update time of the address record
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        /// <summary>
        /// 使用次数 / Usage Count
        /// 该地址被选择使用的次数
        /// Number of times this address has been selected
        /// </summary>
        public int UsageCount { get; set; } = 0;

        /// <summary>
        /// 最后使用时间 / Last Used Time
        /// 该地址最后一次被使用的时间
        /// Last time this address was used
        /// </summary>
        public DateTime? LastUsedAt { get; set; }
    }
}
