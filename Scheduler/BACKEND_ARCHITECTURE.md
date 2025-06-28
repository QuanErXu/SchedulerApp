# Scheduler 后端架构文档

## 概述

本文档描述了Scheduler应用的后端架构改进，包括数据库设计、业务服务层、数据验证和安全机制。

## 数据库架构

### 核心实体表

#### 1. Employers（雇主表）
- **新增字段**：`OvertimeMultiplier`（加班倍率）
- **索引**：Name字段添加索引
- **约束**：名称唯一性验证

#### 2. Shifts（班次表）
- **索引**：EmployerId, StartTime, Status复合索引
- **外键**：EmployerId → Employers.Id

#### 3. WorkRecords（工作记录表）
- **索引**：ShiftId, ClockInTime索引
- **外键**：ShiftId → Shifts.Id

#### 4. PaymentRecords（支付记录表）
- **索引**：EmployerId, Status, PeriodEnd复合索引
- **外键**：EmployerId → Employers.Id

### 新增实体表

#### 5. Users（用户表）
```sql
- Id (PK)
- Username (Unique)
- Email
- DisplayName
- TimeZone
- Language
- Is24HourFormat
- IsActive
- LastLoginAt
- CreatedAt, UpdatedAt
```

#### 6. AppSettings（应用设置表）
```sql
- Id (PK)
- Key (Unique)
- Value
- ValueType
- Description
- IsUserSetting
- UserId (FK)
- CreatedAt, UpdatedAt
```

#### 7. NotificationRecords（通知记录表）
```sql
- Id (PK)
- UserId (FK)
- Type (Indexed)
- Title
- Message
- Status (Indexed)
- ScheduledAt (Indexed)
- SentAt, ReadAt
- RelatedEntityId, RelatedEntityType
- AdditionalData (JSON)
- CreatedAt, UpdatedAt
```

#### 8. AuditLogs（审计日志表）
```sql
- Id (PK)
- UserId (FK, Indexed)
- Action (Indexed)
- EntityType (Indexed)
- EntityId (Indexed)
- Description
- OldValues, NewValues (JSON)
- IpAddress, UserAgent
- CreatedAt (Indexed)
```

## 服务层架构

### 1. DatabaseService（数据访问层）

#### 新增功能：
- **批量操作**：`SaveShiftsBatchAsync`, `DeleteWorkRecordsBatchAsync`
- **复杂查询**：`GetWorkRecordsWithDetailsAsync`, `SearchShiftsAsync`
- **统计方法**：`GetShiftStatisticsByEmployerAsync`, `GetWorkEfficiencyMetricsAsync`
- **通知管理**：`SaveNotificationRecordAsync`, `GetUserNotificationsAsync`

#### 数据模型：
- `WorkRecordWithDetails`：包含关联信息的工作记录
- `ShiftStatistics`：班次统计信息
- `MonthlyWorkHours`：月度工时统计
- `WorkEfficiencyMetrics`：工作效率指标

### 2. PayrollService（工资计算服务）

#### 核心功能：
- `CalculatePaymentAsync`：计算指定期间工资
- `CalculateOvertimePayAsync`：计算加班费
- `GenerateMonthlyPayrollAsync`：生成月度工资单
- `ValidatePaymentAsync`：验证工资计算结果

#### 特性：
- 支持加班费计算（可配置倍率）
- 自动工资期间计算
- 数据验证和错误处理

### 3. ShiftManagementService（班次管理服务）

#### 核心功能：
- `DetectConflictsAsync`：检测班次时间冲突
- `ValidateShiftTimingAsync`：验证班次时间安排
- `AutoUpdateShiftStatusAsync`：自动更新班次状态
- `CreateRecurringShiftsAsync`：创建重复班次

#### 冲突检测：
- 支持多种冲突类型：重叠、包含、完全相同
- 计算重叠时间长度
- 提供冲突解决建议

### 4. NotificationService（通知服务）

#### 核心功能：
- `ScheduleShiftReminderAsync`：安排班次提醒
- `SendPaymentDueNotificationAsync`：发送支付到期通知
- `SendBreakReminderAsync`：发送休息提醒
- `SendShiftConflictNotificationAsync`：发送冲突警告

#### 通知类型：
- 工作提醒（班次开始前15分钟）
- 休息提醒（连续工作2小时后）
- 支付到期提醒
- 班次冲突警告
- 系统更新通知

### 5. DataValidationService（数据验证服务）

#### 验证范围：
- **雇主数据**：名称、时薪、加班倍率、支付周期
- **班次数据**：时间合理性、雇主有效性、冲突检测
- **工作记录**：打卡时间、工时计算、质量评分
- **支付记录**：金额计算、时间段、数据完整性

#### 验证规则：
- 必填字段检查
- 数据类型和范围验证
- 业务逻辑约束
- 跨表数据一致性

### 6. BackupService（备份恢复服务）

#### 核心功能：
- `CreateBackupAsync`：创建完整数据备份
- `RestoreFromBackupAsync`：从备份恢复数据
- `AutoBackupAsync`：自动定期备份
- `GetBackupListAsync`：获取备份文件列表

#### 备份特性：
- ZIP压缩格式
- JSON数据序列化
- 元数据记录
- 自动清理旧备份
- 数据完整性验证

## 数据库迁移

### DatabaseMigrationService

#### 功能：
- 版本控制管理
- 增量迁移脚本
- 数据完整性验证
- 外键约束管理

#### 迁移版本：
- **版本1**：创建新实体表
- **版本2**：添加新字段和索引

## 安全和数据完整性

### 数据验证
- 输入数据格式验证
- 业务规则约束检查
- 跨表引用完整性
- 数据范围合理性验证

### 审计日志
- 所有数据变更记录
- 用户操作追踪
- IP地址和用户代理记录
- JSON格式的变更详情

### 备份安全
- 定期自动备份
- 数据压缩存储
- 备份文件验证
- 恢复数据验证

## 性能优化

### 数据库索引
- 主要查询字段添加索引
- 复合索引优化查询性能
- 外键字段索引

### 批量操作
- 事务批量处理
- 减少数据库往返次数
- 批量插入和更新

### 查询优化
- 复杂查询使用原生SQL
- 分页查询支持
- 结果集缓存

## 使用示例

### 在ViewModel中集成服务

```csharp
public class ExampleViewModel : BaseViewModel
{
    private readonly PayrollService _payrollService;
    private readonly DataValidationService _validationService;
    
    public async Task CreateEmployerAsync(Employer employer)
    {
        // 1. 数据验证
        var validation = await _validationService.ValidateEmployerAsync(employer);
        if (!validation.IsValid)
        {
            await ShowErrorAsync(validation.GetErrorsAsString());
            return;
        }
        
        // 2. 保存数据
        await _databaseService.SaveEmployerAsync(employer);
        
        // 3. 显示成功消息
        await ShowSuccessAsync("雇主创建成功");
    }
}
```

## 部署和配置

### 服务注册
在`MauiProgram.cs`中注册所有服务：

```csharp
builder.Services.AddTransient<PayrollService>();
builder.Services.AddTransient<ShiftManagementService>();
builder.Services.AddTransient<NotificationService>();
builder.Services.AddTransient<DataValidationService>();
builder.Services.AddTransient<BackupService>();
```

### 数据库初始化
应用启动时自动执行：
1. 创建所有表结构
2. 执行数据库迁移
3. 启用外键约束
4. 验证数据完整性

## 未来扩展

### 云同步功能
- RESTful API接口设计
- 离线数据同步
- 冲突解决机制

### 高级分析
- 工作效率分析
- 收入趋势预测
- 个性化建议

### 第三方集成
- 日历同步（Google Calendar, Outlook）
- 支付系统集成
- 企业系统对接

## 总结

新的后端架构提供了：
- 完整的数据验证和安全机制
- 强大的业务逻辑服务层
- 灵活的通知系统
- 可靠的备份恢复功能
- 高性能的数据访问层
- 可扩展的架构设计

这些改进大大提升了应用的稳定性、性能和可维护性，为未来功能扩展奠定了坚实基础。
