using SQLite;
using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 数据库迁移服务
    /// </summary>
    public class DatabaseMigrationService
    {
        private readonly SQLiteAsyncConnection _database;
        private const int CurrentVersion = 2;

        public DatabaseMigrationService(SQLiteAsyncConnection database)
        {
            _database = database;
        }

        /// <summary>
        /// 执行数据库迁移
        /// </summary>
        public async Task MigrateAsync()
        {
            try
            {
                // 确保版本表存在
                await _database.CreateTableAsync<DatabaseVersion>();

                // 获取当前数据库版本
                var currentVersion = await GetCurrentVersionAsync();

                // 执行迁移
                if (currentVersion < CurrentVersion)
                {
                    await ExecuteMigrationsAsync(currentVersion);
                    await UpdateVersionAsync(CurrentVersion);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"数据库迁移失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 获取当前数据库版本
        /// </summary>
        private async Task<int> GetCurrentVersionAsync()
        {
            try
            {
                var version = await _database.Table<DatabaseVersion>()
                    .OrderByDescending(v => v.Version)
                    .FirstOrDefaultAsync();
                return version?.Version ?? 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// 更新数据库版本
        /// </summary>
        private async Task UpdateVersionAsync(int version)
        {
            var versionRecord = new DatabaseVersion
            {
                Version = version,
                AppliedAt = DateTime.Now,
                Description = $"Migration to version {version}"
            };
            await _database.InsertAsync(versionRecord);
        }

        /// <summary>
        /// 执行迁移脚本
        /// </summary>
        private async Task ExecuteMigrationsAsync(int fromVersion)
        {
            // 版本1：创建新表
            if (fromVersion < 1)
            {
                await MigrateToVersion1Async();
            }

            // 版本2：添加新字段和索引
            if (fromVersion < 2)
            {
                await MigrateToVersion2Async();
            }
        }

        /// <summary>
        /// 迁移到版本1：创建新表
        /// </summary>
        private async Task MigrateToVersion1Async()
        {
            // 创建新表
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<AppSettings>();
            await _database.CreateTableAsync<NotificationRecord>();
            await _database.CreateTableAsync<AuditLog>();

            System.Diagnostics.Debug.WriteLine("数据库迁移到版本1完成");
        }

        /// <summary>
        /// 迁移到版本2：添加新字段
        /// </summary>
        private async Task MigrateToVersion2Async()
        {
            try
            {
                // 为Employer表添加OvertimeMultiplier字段
                await _database.ExecuteAsync(
                    "ALTER TABLE Employers ADD COLUMN OvertimeMultiplier DECIMAL DEFAULT 1.5");

                System.Diagnostics.Debug.WriteLine("数据库迁移到版本2完成");
            }
            catch (Exception ex)
            {
                // 如果字段已存在，忽略错误
                if (!ex.Message.Contains("duplicate column"))
                {
                    throw;
                }
            }
        }

        /// <summary>
        /// 创建外键约束（SQLite需要手动处理）
        /// </summary>
        public async Task CreateForeignKeyConstraintsAsync()
        {
            try
            {
                // 启用外键约束
                await _database.ExecuteAsync("PRAGMA foreign_keys = ON");

                System.Diagnostics.Debug.WriteLine("外键约束已启用");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"启用外键约束失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 验证数据完整性
        /// </summary>
        public async Task<bool> ValidateDataIntegrityAsync()
        {
            try
            {
                // 检查孤立的WorkRecord
                var orphanedWorkRecords = await _database.QueryAsync<WorkRecord>(
                    "SELECT * FROM WorkRecords WHERE ShiftId NOT IN (SELECT Id FROM Shifts)");

                // 检查孤立的Shift
                var orphanedShifts = await _database.QueryAsync<Shift>(
                    "SELECT * FROM Shifts WHERE EmployerId NOT IN (SELECT Id FROM Employers)");

                // 检查孤立的PaymentRecord
                var orphanedPayments = await _database.QueryAsync<PaymentRecord>(
                    "SELECT * FROM PaymentRecords WHERE EmployerId NOT IN (SELECT Id FROM Employers)");

                if (orphanedWorkRecords.Any() || orphanedShifts.Any() || orphanedPayments.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"发现数据完整性问题: " +
                        $"孤立WorkRecord: {orphanedWorkRecords.Count}, " +
                        $"孤立Shift: {orphanedShifts.Count}, " +
                        $"孤立PaymentRecord: {orphanedPayments.Count}");
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"数据完整性验证失败: {ex.Message}");
                return false;
            }
        }
    }

    /// <summary>
    /// 数据库版本记录
    /// </summary>
    [Table("DatabaseVersions")]
    public class DatabaseVersion
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public int Version { get; set; }

        public DateTime AppliedAt { get; set; }

        [SQLite.MaxLength(200)]
        public string? Description { get; set; }
    }
}
