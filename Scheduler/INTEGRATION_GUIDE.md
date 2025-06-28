# 后端服务集成指南

## 概述

本指南说明如何在现有的ViewModel中集成新开发的后端服务，以提升应用的功能性和稳定性。

## 服务注入

### 1. 在ViewModel构造函数中注入服务

```csharp
public class LogViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;
    private readonly DataValidationService _validationService;
    private readonly ShiftManagementService _shiftManagementService;
    private readonly NotificationService _notificationService;

    public LogViewModel(
        DatabaseService databaseService,
        DataValidationService validationService,
        ShiftManagementService shiftManagementService,
        NotificationService notificationService)
    {
        _databaseService = databaseService;
        _validationService = validationService;
        _shiftManagementService = shiftManagementService;
        _notificationService = notificationService;
    }
}
```

## 具体集成示例

### 1. LogViewModel 增强

#### 改进打卡功能
```csharp
[RelayCommand]
private async Task MarkInAsync()
{
    if (!CanMarkIn) return;

    await SafeExecuteAsync(async () =>
    {
        // 1. 创建工作记录
        var workRecord = new WorkRecord
        {
            ShiftId = CurrentShift.Id,
            ClockInTime = DateTime.Now,
            IsOnTime = DateTime.Now <= CurrentShift.StartTime.AddMinutes(5)
        };

        // 2. 数据验证
        var validation = await _validationService.ValidateWorkRecordAsync(workRecord);
        if (!validation.IsValid)
        {
            await ShowErrorAsync(validation.GetErrorsAsString());
            return;
        }

        // 3. 保存记录
        await _databaseService.SaveWorkRecordAsync(workRecord);

        // 4. 更新班次状态
        CurrentShift.Status = ShiftStatus.InProgress;
        await _databaseService.SaveShiftAsync(CurrentShift);

        // 5. 安排休息提醒
        await _notificationService.SendBreakReminderAsync(workRecord);

        // 6. 更新UI状态
        IsWorking = true;
        CanMarkIn = false;
        CanMarkOut = true;
    });
}
```

#### 改进下班打卡
```csharp
[RelayCommand]
private async Task MarkOutAsync()
{
    if (!CanMarkOut) return;

    await SafeExecuteAsync(async () =>
    {
        // 1. 获取当前工作记录
        var workRecord = await _databaseService.GetWorkRecordByShiftAsync(CurrentShift.Id);
        if (workRecord == null) return;

        // 2. 更新下班时间
        workRecord.ClockOutTime = DateTime.Now;
        workRecord.ActualHours = workRecord.CalculatedHours;

        // 3. 验证工作记录
        var validation = await _validationService.ValidateWorkRecordAsync(workRecord);
        if (!validation.IsValid)
        {
            await ShowErrorAsync(validation.GetErrorsAsString());
            return;
        }

        // 4. 保存记录
        await _databaseService.SaveWorkRecordAsync(workRecord);

        // 5. 完成班次
        CurrentShift.Status = ShiftStatus.Completed;
        await _databaseService.SaveShiftAsync(CurrentShift);

        // 6. 更新UI状态
        IsWorking = false;
        CanMarkIn = true;
        CanMarkOut = false;

        await ShowSuccessAsync("下班打卡成功！");
    });
}
```

### 2. CalendarViewModel 增强

#### 改进班次创建
```csharp
[RelayCommand]
private async Task AddShiftAsync()
{
    await SafeExecuteAsync(async () =>
    {
        var shift = new Shift
        {
            EmployerId = SelectedEmployer.Id,
            StartTime = SelectedDate.Add(SelectedStartTime),
            EndTime = SelectedDate.Add(SelectedEndTime),
            Location = ShiftLocation,
            Description = ShiftDescription
        };

        // 1. 验证班次数据
        var validation = await _shiftManagementService.ValidateShiftTimingAsync(shift);
        if (!validation.IsValid)
        {
            await ShowErrorAsync(string.Join("\n", validation.Errors));
            return;
        }

        // 2. 检查冲突
        if (validation.HasConflicts)
        {
            var conflictMessage = $"检测到 {validation.Conflicts.Count} 个时间冲突，是否继续创建？";
            var proceed = await ShowConfirmAsync(conflictMessage, "时间冲突");
            if (!proceed) return;

            // 发送冲突通知
            await _notificationService.SendShiftConflictNotificationAsync(validation.Conflicts);
        }

        // 3. 保存班次
        await _databaseService.SaveShiftAsync(shift);

        // 4. 安排提醒通知
        await _notificationService.ScheduleShiftReminderAsync(shift);

        // 5. 刷新日历
        await LoadDataAsync();

        await ShowSuccessAsync("班次创建成功！");
    });
}
```

### 3. PayViewModel 增强

#### 改进工资计算
```csharp
[RelayCommand]
private async Task GeneratePayrollAsync()
{
    await SafeExecuteAsync(async () =>
    {
        var currentMonth = DateTime.Today;
        var startDate = new DateTime(currentMonth.Year, currentMonth.Month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        // 1. 生成月度工资单
        var paymentRecords = await _payrollService.GenerateMonthlyPayrollAsync(
            currentMonth.Year, currentMonth.Month);

        // 2. 验证每个支付记录
        var validPayments = new List<PaymentRecord>();
        foreach (var payment in paymentRecords)
        {
            var validation = await _payrollService.ValidatePaymentAsync(payment);
            if (validation.IsValid)
            {
                validPayments.Add(payment);
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"支付记录验证失败: {validation.GetErrorsAsString()}");
            }
        }

        // 3. 发送支付提醒
        foreach (var payment in validPayments.Where(p => p.Status == PaymentStatus.Pending))
        {
            await _notificationService.SendPaymentDueNotificationAsync(payment);
        }

        // 4. 刷新数据
        await LoadDataAsync();

        await ShowSuccessAsync($"成功生成 {validPayments.Count} 条工资记录");
    });
}
```

#### 改进收入统计
```csharp
private async Task LoadIncomeStatisticsAsync()
{
    // 1. 获取工作效率指标
    var metrics = await _databaseService.GetWorkEfficiencyMetricsAsync();
    
    // 2. 获取收入趋势
    var incomeTrend = await _databaseService.GetIncomeTrendAsync(12);
    
    // 3. 获取顶级雇主
    var topEmployers = await _databaseService.GetTopPerformingEmployersAsync(5);

    // 4. 更新UI
    TotalWorkHours = metrics.TotalWorkHours;
    OnTimePercentage = metrics.OnTimePercentage;
    
    // 更新收入趋势图表数据
    IncomeTrendData.Clear();
    foreach (var trend in incomeTrend)
    {
        IncomeTrendData.Add(trend);
    }
}
```

### 4. SetViewModel 增强

#### 改进备份功能
```csharp
[RelayCommand]
private async Task BackupSyncAsync()
{
    await SafeExecuteAsync(async () =>
    {
        // 1. 创建备份
        var backupPath = await _backupService.CreateBackupAsync();
        
        // 2. 验证备份
        if (File.Exists(backupPath))
        {
            var fileInfo = new FileInfo(backupPath);
            await ShowSuccessAsync($"备份创建成功！\n文件大小: {fileInfo.Length / 1024} KB");
        }
        else
        {
            await ShowErrorAsync("备份创建失败");
        }
    });
}

[RelayCommand]
private async Task RestoreBackupAsync()
{
    await SafeExecuteAsync(async () =>
    {
        // 1. 获取备份列表
        var backups = await _backupService.GetBackupListAsync();
        if (!backups.Any())
        {
            await ShowErrorAsync("没有找到备份文件");
            return;
        }

        // 2. 选择最新备份（实际应用中应该让用户选择）
        var latestBackup = backups.First();
        
        // 3. 确认恢复操作
        var confirm = await ShowConfirmAsync(
            $"确定要从备份恢复数据吗？\n备份时间: {latestBackup.CreatedAt:yyyy-MM-dd HH:mm}\n这将覆盖当前所有数据！",
            "确认恢复");
        
        if (!confirm) return;

        // 4. 执行恢复
        var success = await _backupService.RestoreFromBackupAsync(latestBackup.FilePath);
        
        if (success)
        {
            await ShowSuccessAsync("数据恢复成功！");
        }
        else
        {
            await ShowErrorAsync("数据恢复失败");
        }
    });
}
```

## 定期维护任务

### 在App.xaml.cs中添加定期任务

```csharp
public partial class App : Application
{
    private Timer? _maintenanceTimer;

    protected override void OnStart()
    {
        base.OnStart();
        
        // 启动定期维护任务（每小时执行一次）
        _maintenanceTimer = new Timer(async _ => await PerformMaintenanceAsync(), 
            null, TimeSpan.Zero, TimeSpan.FromHours(1));
    }

    private async Task PerformMaintenanceAsync()
    {
        try
        {
            var serviceProvider = Handler?.MauiContext?.Services;
            if (serviceProvider == null) return;

            var shiftManagement = serviceProvider.GetService<ShiftManagementService>();
            var notificationService = serviceProvider.GetService<NotificationService>();
            var backupService = serviceProvider.GetService<BackupService>();

            // 1. 自动更新班次状态
            await shiftManagement?.AutoUpdateShiftStatusAsync();

            // 2. 检查逾期支付通知
            await notificationService?.CheckAndSendOverduePaymentNotificationsAsync();

            // 3. 执行自动备份
            await backupService?.AutoBackupAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"定期维护任务失败: {ex.Message}");
        }
    }
}
```

## 错误处理改进

### 在BaseViewModel中添加验证支持

```csharp
public abstract partial class BaseViewModel : ObservableObject
{
    /// <summary>
    /// 显示验证错误
    /// </summary>
    protected async Task ShowValidationErrorsAsync(ValidationResult validation)
    {
        if (!validation.IsValid)
        {
            await ShowErrorAsync(validation.GetErrorsAsString(), "数据验证失败");
        }
        
        if (validation.Warnings.Any())
        {
            await ShowErrorAsync(validation.GetWarningsAsString(), "警告");
        }
    }

    /// <summary>
    /// 安全执行带验证的操作
    /// </summary>
    protected async Task<bool> SafeExecuteWithValidationAsync<T>(
        T data, 
        Func<T, Task<ValidationResult>> validator,
        Func<T, Task> operation)
    {
        try
        {
            IsBusy = true;

            // 验证数据
            var validation = await validator(data);
            if (!validation.IsValid)
            {
                await ShowValidationErrorsAsync(validation);
                return false;
            }

            // 执行操作
            await operation(data);
            return true;
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"操作失败: {ex.Message}");
            return false;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
```

## 性能优化建议

### 1. 使用批量操作
```csharp
// 批量保存班次
await _databaseService.SaveShiftsBatchAsync(shifts);

// 批量更新支付状态
await _databaseService.UpdatePaymentStatusBatchAsync(payments);
```

### 2. 异步加载数据
```csharp
// 并行加载多个数据源
var tasks = new[]
{
    _databaseService.GetEmployersAsync(),
    _databaseService.GetTodayShiftsAsync(),
    _databaseService.GetWorkRecordsAsync()
};

var results = await Task.WhenAll(tasks);
```

### 3. 缓存常用数据
```csharp
private List<Employer>? _cachedEmployers;

private async Task<List<Employer>> GetEmployersAsync()
{
    if (_cachedEmployers == null)
    {
        _cachedEmployers = await _databaseService.GetEmployersAsync();
    }
    return _cachedEmployers;
}
```

## 测试集成

### 在开发模式下运行测试

```csharp
#if DEBUG
public async Task RunDevelopmentTestsAsync()
{
    var serviceProvider = Handler?.MauiContext?.Services;
    if (serviceProvider == null) return;

    var testService = new ServiceTests(
        serviceProvider.GetRequiredService<DatabaseService>(),
        serviceProvider.GetRequiredService<PayrollService>(),
        serviceProvider.GetRequiredService<ShiftManagementService>(),
        serviceProvider.GetRequiredService<DataValidationService>(),
        serviceProvider.GetRequiredService<BackupService>()
    );

    var success = await testService.RunAllTestsAsync();
    System.Diagnostics.Debug.WriteLine($"开发测试结果: {(success ? "通过" : "失败")}");
}
#endif
```

## 总结

通过集成这些新的后端服务，您的应用将获得：

1. **更强的数据验证** - 防止无效数据进入系统
2. **智能的业务逻辑** - 自动化工资计算、班次管理等
3. **可靠的通知系统** - 及时提醒用户重要事件
4. **完善的备份机制** - 保护用户数据安全
5. **高性能的数据访问** - 批量操作和优化查询

建议按照优先级逐步集成这些功能，确保每个功能都经过充分测试后再部署到生产环境。
