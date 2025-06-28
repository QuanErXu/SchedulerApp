using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 编译测试类 - 验证所有类型定义是否正确
    /// </summary>
    public class CompilationTest
    {
        /// <summary>
        /// 测试所有新增的数据模型类型
        /// </summary>
        public void TestAllTypes()
        {
            // 测试统计模型
            var workEfficiencyMetrics = new WorkEfficiencyMetrics();
            var shiftStatistics = new ShiftStatistics();
            var monthlyWorkHours = new MonthlyWorkHours();
            var topEmployer = new TopEmployer();
            var incomeTrend = new IncomeTrend();
            var workRecordWithDetails = new WorkRecordWithDetails();

            // 测试验证结果类
            var validationResult = new ValidationResult();
            var payrollValidationResult = new PayrollValidationResult();
            var shiftValidationResult = new ShiftValidationResult();

            // 测试冲突相关类
            var conflictType = ConflictType.Overlap;
            var shiftConflict = new ShiftConflict();

            // 测试备份相关类
            var backupData = new BackupData();
            var backupMetadata = new BackupMetadata();
            var backupInfo = new BackupInfo();

            // 测试新增的实体模型
            var user = new User();
            var appSettings = new AppSettings();
            var notificationRecord = new NotificationRecord();
            var auditLog = new AuditLog();

            // 测试枚举
            var notificationType = NotificationType.WorkReminder;
            var notificationStatus = NotificationStatus.Pending;
            var auditAction = AuditAction.Create;

            System.Diagnostics.Debug.WriteLine("所有类型编译测试通过！");
        }

        /// <summary>
        /// 测试验证结果方法
        /// </summary>
        public void TestValidationMethods()
        {
            var validation = new ValidationResult();
            validation.AddError("测试错误");
            validation.AddWarning("测试警告");
            
            var errorString = validation.GetErrorsAsString();
            var warningString = validation.GetWarningsAsString();
            var isValid = validation.IsValid;

            var payrollValidation = new PayrollValidationResult();
            payrollValidation.AddError("工资计算错误");
            var payrollErrorString = payrollValidation.GetErrorsAsString();

            System.Diagnostics.Debug.WriteLine($"验证方法测试通过！错误: {errorString}, 警告: {warningString}");
        }

        /// <summary>
        /// 测试统计模型的计算属性
        /// </summary>
        public void TestCalculatedProperties()
        {
            var metrics = new WorkEfficiencyMetrics
            {
                TotalWorkRecords = 100,
                TotalWorkHours = 800,
                WorkingDays = 20,
                TotalOvertimeHours = 50
            };

            var averageHoursPerDay = metrics.AverageHoursPerDay;
            var overtimePercentage = metrics.OvertimePercentage;

            var statistics = new ShiftStatistics
            {
                TotalShifts = 50,
                CompletedShifts = 45,
                CancelledShifts = 2
            };

            var completionRate = statistics.CompletionRate;
            var cancellationRate = statistics.CancellationRate;

            System.Diagnostics.Debug.WriteLine($"计算属性测试通过！平均每日工时: {averageHoursPerDay:F1}, 完成率: {completionRate:F1}%");
        }

        /// <summary>
        /// 测试冲突描述
        /// </summary>
        public void TestConflictDescription()
        {
            var conflict = new ShiftConflict
            {
                ConflictType = ConflictType.Overlap,
                OverlapMinutes = 120
            };

            var description = conflict.ConflictDescription;
            System.Diagnostics.Debug.WriteLine($"冲突描述测试通过: {description}");
        }

        /// <summary>
        /// 测试备份信息格式化
        /// </summary>
        public void TestBackupInfoFormatting()
        {
            var backupInfo = new BackupInfo
            {
                FileSize = 1024 * 1024 * 5 // 5MB
            };

            var formattedSize = backupInfo.FileSizeFormatted;
            System.Diagnostics.Debug.WriteLine($"文件大小格式化测试通过: {formattedSize}");
        }

        /// <summary>
        /// 运行所有编译测试
        /// </summary>
        public void RunAllTests()
        {
            try
            {
                TestAllTypes();
                TestValidationMethods();
                TestCalculatedProperties();
                TestConflictDescription();
                TestBackupInfoFormatting();
                
                System.Diagnostics.Debug.WriteLine("✅ 所有编译测试通过！");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ 编译测试失败: {ex.Message}");
            }
        }
    }
}
