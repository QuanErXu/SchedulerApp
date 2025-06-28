using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 服务功能测试类 - 用于验证新后端服务的基本功能
    /// </summary>
    public class ServiceTests
    {
        private readonly DatabaseService _databaseService;
        private readonly PayrollService _payrollService;
        private readonly ShiftManagementService _shiftManagementService;
        private readonly DataValidationService _validationService;
        private readonly BackupService _backupService;

        public ServiceTests(
            DatabaseService databaseService,
            PayrollService payrollService,
            ShiftManagementService shiftManagementService,
            DataValidationService validationService,
            BackupService backupService)
        {
            _databaseService = databaseService;
            _payrollService = payrollService;
            _shiftManagementService = shiftManagementService;
            _validationService = validationService;
            _backupService = backupService;
        }

        /// <summary>
        /// 测试数据验证服务
        /// </summary>
        public async Task<bool> TestDataValidationServiceAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试数据验证服务 ===");

                // 测试雇主验证
                var employer = new Employer
                {
                    Name = "测试雇主",
                    HourlyRate = 25.50m,
                    OvertimeMultiplier = 1.5m,
                    PaymentCycleDays = 30,
                    Color = "#FF5722"
                };

                var employerValidation = await _validationService.ValidateEmployerAsync(employer);
                System.Diagnostics.Debug.WriteLine($"雇主验证结果: {(employerValidation.IsValid ? "通过" : "失败")}");
                if (!employerValidation.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine($"错误: {employerValidation.GetErrorsAsString()}");
                }

                // 测试班次验证
                var shift = new Shift
                {
                    EmployerId = 1,
                    StartTime = DateTime.Today.AddHours(9),
                    EndTime = DateTime.Today.AddHours(17),
                    Location = "测试地点",
                    Description = "测试班次"
                };

                var shiftValidation = await _shiftManagementService.ValidateShiftTimingAsync(shift);
                System.Diagnostics.Debug.WriteLine($"班次验证结果: {(shiftValidation.IsValid ? "通过" : "失败")}");

                return employerValidation.IsValid && shiftValidation.IsValid;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"数据验证测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 测试工资计算服务
        /// </summary>
        public async Task<bool> TestPayrollServiceAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试工资计算服务 ===");

                // 创建测试雇主
                var employer = new Employer
                {
                    Name = "工资测试雇主",
                    HourlyRate = 20.00m,
                    OvertimeMultiplier = 1.5m,
                    PaymentCycleDays = 30
                };
                await _databaseService.SaveEmployerAsync(employer);

                // 获取保存后的雇主（获取ID）
                var savedEmployers = await _databaseService.GetEmployersAsync();
                var testEmployer = savedEmployers.FirstOrDefault(e => e.Name == "工资测试雇主");
                
                if (testEmployer == null)
                {
                    System.Diagnostics.Debug.WriteLine("测试雇主创建失败");
                    return false;
                }

                // 计算测试期间的工资
                var startDate = DateTime.Today.AddDays(-30);
                var endDate = DateTime.Today;
                
                var payment = await _payrollService.CalculatePaymentAsync(testEmployer.Id, startDate, endDate);
                System.Diagnostics.Debug.WriteLine($"计算的工资: ${payment.TotalAmount:F2}");

                // 验证工资计算
                var validation = await _payrollService.ValidatePaymentAsync(payment);
                System.Diagnostics.Debug.WriteLine($"工资验证结果: {(validation.IsValid ? "通过" : "失败")}");

                return validation.IsValid;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"工资计算测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 测试班次管理服务
        /// </summary>
        public async Task<bool> TestShiftManagementServiceAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试班次管理服务 ===");

                // 创建测试班次
                var shift1 = new Shift
                {
                    EmployerId = 1,
                    StartTime = DateTime.Today.AddHours(9),
                    EndTime = DateTime.Today.AddHours(17),
                    Description = "测试班次1"
                };

                var shift2 = new Shift
                {
                    EmployerId = 1,
                    StartTime = DateTime.Today.AddHours(15), // 与shift1重叠
                    EndTime = DateTime.Today.AddHours(23),
                    Description = "测试班次2"
                };

                // 检测冲突
                var conflicts = await _shiftManagementService.DetectConflictsAsync(shift2);
                System.Diagnostics.Debug.WriteLine($"检测到冲突数量: {conflicts.Count}");

                // 测试自动状态更新
                await _shiftManagementService.AutoUpdateShiftStatusAsync();
                System.Diagnostics.Debug.WriteLine("自动状态更新完成");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"班次管理测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 测试数据库统计功能
        /// </summary>
        public async Task<bool> TestDatabaseStatisticsAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试数据库统计功能 ===");

                // 测试工作效率指标
                var metrics = await _databaseService.GetWorkEfficiencyMetricsAsync();
                System.Diagnostics.Debug.WriteLine($"总工作记录: {metrics.TotalWorkRecords}");
                System.Diagnostics.Debug.WriteLine($"总工作时长: {metrics.TotalWorkHours:F1} 小时");
                System.Diagnostics.Debug.WriteLine($"准时率: {metrics.OnTimePercentage:F1}%");

                // 测试顶级雇主统计
                var topEmployers = await _databaseService.GetTopPerformingEmployersAsync(3);
                System.Diagnostics.Debug.WriteLine($"顶级雇主数量: {topEmployers.Count}");

                // 测试收入趋势
                var incomeTrend = await _databaseService.GetIncomeTrendAsync(6);
                System.Diagnostics.Debug.WriteLine($"收入趋势数据点: {incomeTrend.Count}");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"数据库统计测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 测试备份服务
        /// </summary>
        public async Task<bool> TestBackupServiceAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试备份服务 ===");

                // 创建备份
                var backupPath = await _backupService.CreateBackupAsync();
                System.Diagnostics.Debug.WriteLine($"备份文件路径: {backupPath}");

                // 验证备份文件存在
                if (!File.Exists(backupPath))
                {
                    System.Diagnostics.Debug.WriteLine("备份文件创建失败");
                    return false;
                }

                // 获取备份列表
                var backupList = await _backupService.GetBackupListAsync();
                System.Diagnostics.Debug.WriteLine($"备份文件数量: {backupList.Count}");

                // 测试自动备份
                var autoBackupResult = await _backupService.AutoBackupAsync();
                System.Diagnostics.Debug.WriteLine($"自动备份结果: {(autoBackupResult ? "成功" : "跳过")}");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"备份服务测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 运行所有测试
        /// </summary>
        public async Task<bool> RunAllTestsAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("开始运行后端服务测试...");

                var results = new List<bool>
                {
                    await TestDataValidationServiceAsync(),
                    await TestPayrollServiceAsync(),
                    await TestShiftManagementServiceAsync(),
                    await TestDatabaseStatisticsAsync(),
                    await TestBackupServiceAsync()
                };

                var passedTests = results.Count(r => r);
                var totalTests = results.Count;

                System.Diagnostics.Debug.WriteLine($"测试完成: {passedTests}/{totalTests} 通过");

                return passedTests == totalTests;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"测试运行失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 测试批量操作性能
        /// </summary>
        public async Task<bool> TestBatchOperationsAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== 测试批量操作性能 ===");

                var stopwatch = System.Diagnostics.Stopwatch.StartNew();

                // 创建测试数据
                var employers = new List<Employer>();
                for (int i = 0; i < 10; i++)
                {
                    employers.Add(new Employer
                    {
                        Name = $"批量测试雇主{i}",
                        HourlyRate = 20 + i,
                        PaymentCycleDays = 30
                    });
                }

                // 批量保存
                await _databaseService.SaveEmployersBatchAsync(employers);
                
                stopwatch.Stop();
                System.Diagnostics.Debug.WriteLine($"批量保存10个雇主耗时: {stopwatch.ElapsedMilliseconds}ms");

                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"批量操作测试失败: {ex.Message}");
                return false;
            }
        }
    }
}
