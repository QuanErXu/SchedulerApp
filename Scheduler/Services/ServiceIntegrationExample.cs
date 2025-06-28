using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 服务集成示例 - 展示如何在ViewModel中使用新的后端服务
    /// </summary>
    public class ServiceIntegrationExample
    {
        private readonly DatabaseService _databaseService;
        private readonly PayrollService _payrollService;
        private readonly ShiftManagementService _shiftManagementService;
        private readonly NotificationService _notificationService;
        private readonly DataValidationService _validationService;
        private readonly BackupService _backupService;

        public ServiceIntegrationExample(
            DatabaseService databaseService,
            PayrollService payrollService,
            ShiftManagementService shiftManagementService,
            NotificationService notificationService,
            DataValidationService validationService,
            BackupService backupService)
        {
            _databaseService = databaseService;
            _payrollService = payrollService;
            _shiftManagementService = shiftManagementService;
            _notificationService = notificationService;
            _validationService = validationService;
            _backupService = backupService;
        }

        /// <summary>
        /// 示例：创建新雇主的完整流程
        /// </summary>
        public async Task<bool> CreateEmployerWithValidationAsync(Employer employer)
        {
            try
            {
                // 1. 数据验证
                var validationResult = await _validationService.ValidateEmployerAsync(employer);
                if (!validationResult.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine($"雇主数据验证失败: {validationResult.GetErrorsAsString()}");
                    return false;
                }

                // 2. 保存到数据库
                var employerId = await _databaseService.SaveEmployerAsync(employer);
                
                // 3. 记录审计日志
                // await _databaseService.SaveAuditLogAsync(new AuditLog
                // {
                //     Action = AuditAction.Create,
                //     EntityType = "Employer",
                //     EntityId = employerId,
                //     Description = $"创建新雇主: {employer.Name}"
                // });

                System.Diagnostics.Debug.WriteLine($"雇主创建成功: {employer.Name}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"创建雇主失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 示例：创建班次并检查冲突
        /// </summary>
        public async Task<bool> CreateShiftWithConflictCheckAsync(Shift shift)
        {
            try
            {
                // 1. 验证班次数据
                var validationResult = await _shiftManagementService.ValidateShiftTimingAsync(shift);
                if (!validationResult.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine($"班次验证失败: {string.Join(", ", validationResult.Errors)}");
                    return false;
                }

                // 2. 检查冲突
                if (validationResult.HasConflicts)
                {
                    System.Diagnostics.Debug.WriteLine($"检测到班次冲突: {validationResult.Conflicts.Count} 个");
                    
                    // 发送冲突通知
                    await _notificationService.SendShiftConflictNotificationAsync(validationResult.Conflicts);
                    
                    // 根据业务需求决定是否继续创建
                    // 这里假设有冲突就不创建
                    return false;
                }

                // 3. 保存班次
                var shiftId = await _databaseService.SaveShiftAsync(shift);
                
                // 4. 安排提醒通知
                await _notificationService.ScheduleShiftReminderAsync(shift);

                System.Diagnostics.Debug.WriteLine($"班次创建成功: {shift.Description}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"创建班次失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 示例：完成工作记录并计算工资
        /// </summary>
        public async Task<bool> CompleteWorkRecordAsync(WorkRecord workRecord)
        {
            try
            {
                // 1. 验证工作记录
                var validationResult = await _validationService.ValidateWorkRecordAsync(workRecord);
                if (!validationResult.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine($"工作记录验证失败: {validationResult.GetErrorsAsString()}");
                    return false;
                }

                // 2. 保存工作记录
                await _databaseService.SaveWorkRecordAsync(workRecord);

                // 3. 更新班次状态
                var shift = await _databaseService.GetShiftByIdAsync(workRecord.ShiftId);
                if (shift != null)
                {
                    shift.Status = ShiftStatus.Completed;
                    await _databaseService.SaveShiftAsync(shift);
                }

                // 4. 检查是否需要生成支付记录
                var employer = await _databaseService.GetEmployerAsync(shift!.EmployerId);
                if (employer != null)
                {
                    // 检查是否到了支付周期
                    var lastPayment = await _databaseService.GetPaymentRecordsByEmployerAsync(employer.Id);
                    var lastPaymentDate = lastPayment.LastOrDefault()?.PeriodEnd ?? DateTime.MinValue;
                    
                    if ((DateTime.Now - lastPaymentDate).Days >= employer.PaymentCycleDays)
                    {
                        // 生成新的支付记录
                        var payment = await _payrollService.CalculatePaymentAsync(
                            employer.Id, 
                            lastPaymentDate.AddDays(1), 
                            DateTime.Today);
                        
                        await _databaseService.SavePaymentRecordAsync(payment);
                        System.Diagnostics.Debug.WriteLine($"自动生成支付记录: ${payment.TotalAmount:F2}");
                    }
                }

                System.Diagnostics.Debug.WriteLine("工作记录完成处理成功");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"完成工作记录失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 示例：生成月度工资报告
        /// </summary>
        public async Task<List<PaymentRecord>> GenerateMonthlyPayrollReportAsync(int year, int month)
        {
            try
            {
                // 1. 生成月度工资单
                var paymentRecords = await _payrollService.GenerateMonthlyPayrollAsync(year, month);

                // 2. 验证每个支付记录
                var validPayments = new List<PaymentRecord>();
                foreach (var payment in paymentRecords)
                {
                    var validationResult = await _payrollService.ValidatePaymentAsync(payment);
                    if (validationResult.IsValid)
                    {
                        validPayments.Add(payment);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"支付记录验证失败: {validationResult.GetErrorsAsString()}");
                    }
                }

                // 3. 发送支付提醒通知
                foreach (var payment in validPayments.Where(p => p.Status == PaymentStatus.Pending))
                {
                    await _notificationService.SendPaymentDueNotificationAsync(payment);
                }

                System.Diagnostics.Debug.WriteLine($"月度工资报告生成完成: {validPayments.Count} 条记录");
                return validPayments;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"生成月度工资报告失败: {ex.Message}");
                return new List<PaymentRecord>();
            }
        }

        /// <summary>
        /// 示例：执行数据备份
        /// </summary>
        public async Task<bool> PerformBackupAsync()
        {
            try
            {
                // 1. 创建备份
                var backupPath = await _backupService.CreateBackupAsync();
                
                // 2. 验证备份文件
                if (File.Exists(backupPath))
                {
                    var fileInfo = new FileInfo(backupPath);
                    System.Diagnostics.Debug.WriteLine($"备份创建成功: {backupPath}, 大小: {fileInfo.Length} 字节");
                    
                    // 3. 可选：上传到云存储
                    // await UploadBackupToCloudAsync(backupPath);
                    
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"执行备份失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 示例：获取工作效率统计
        /// </summary>
        public async Task<WorkEfficiencyMetrics> GetWorkEfficiencyReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                // 1. 获取基础效率指标
                var metrics = await _databaseService.GetWorkEfficiencyMetricsAsync(startDate, endDate);

                // 2. 获取顶级雇主信息
                var topEmployers = await _databaseService.GetTopPerformingEmployersAsync(5);

                // 3. 获取收入趋势
                var incomeTrend = await _databaseService.GetIncomeTrendAsync(12);

                System.Diagnostics.Debug.WriteLine($"效率报告生成完成: 总工时 {metrics.TotalWorkHours:F1} 小时");
                return metrics;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取工作效率报告失败: {ex.Message}");
                return new WorkEfficiencyMetrics();
            }
        }

        /// <summary>
        /// 示例：定期维护任务
        /// </summary>
        public async Task PerformMaintenanceTasksAsync()
        {
            try
            {
                // 1. 自动更新班次状态
                await _shiftManagementService.AutoUpdateShiftStatusAsync();

                // 2. 检查并发送逾期支付通知
                await _notificationService.CheckAndSendOverduePaymentNotificationsAsync();

                // 3. 执行自动备份
                await _backupService.AutoBackupAsync();

                // 4. 清理旧通知记录（保留最近1000条）
                // await CleanupOldNotificationsAsync(1000);

                System.Diagnostics.Debug.WriteLine("定期维护任务完成");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"定期维护任务失败: {ex.Message}");
            }
        }
    }
}
