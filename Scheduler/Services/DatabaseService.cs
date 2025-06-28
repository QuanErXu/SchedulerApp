using SQLite;
using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// Database service class
    /// </summary>
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;
        private readonly string _databasePath;
        private DatabaseMigrationService? _migrationService;

        public DatabaseService()
        {
            _databasePath = Path.Combine(FileSystem.AppDataDirectory, "scheduler.db");
        }

        /// <summary>
        /// Initialize database connection
        /// </summary>
        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(_databasePath);

            // 创建迁移服务
            _migrationService = new DatabaseMigrationService(_database);

            // 创建基础表
            await _database.CreateTableAsync<Employer>();
            await _database.CreateTableAsync<Shift>();
            await _database.CreateTableAsync<WorkRecord>();
            await _database.CreateTableAsync<PaymentRecord>();

            // 创建新增表
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<AppSettings>();
            await _database.CreateTableAsync<NotificationRecord>();
            await _database.CreateTableAsync<AuditLog>();

            // 执行数据库迁移
            await _migrationService.MigrateAsync();

            // 启用外键约束
            await _migrationService.CreateForeignKeyConstraintsAsync();

            // 验证数据完整性
            var isValid = await _migrationService.ValidateDataIntegrityAsync();
            if (!isValid)
            {
                System.Diagnostics.Debug.WriteLine("数据完整性验证失败，请检查数据库");
            }
        }

        #region Employer Operations

        /// <summary>
        /// Get all active employers
        /// </summary>
        public async Task<List<Employer>> GetEmployersAsync()
        {
            await InitAsync();

            // 检查是否有雇主数据，如果没有则创建测试数据
            var count = await _database!.Table<Employer>().Where(e => e.IsActive).CountAsync();
            if (count == 0)
            {
                await CreateSampleEmployersAsync();
                await CreateSamplePaymentRecordsAsync(); // 同时创建示例支付记录
            }

            return await _database!.Table<Employer>()
                .Where(e => e.IsActive)
                .OrderBy(e => e.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Get employer by ID
        /// </summary>
        public async Task<Employer?> GetEmployerAsync(int id)
        {
            await InitAsync();
            return await _database!.FindAsync<Employer>(id);
        }

        /// <summary>
        /// Save employer (insert or update)
        /// </summary>
        public async Task<int> SaveEmployerAsync(Employer employer)
        {
            await InitAsync();
            employer.UpdatedAt = DateTime.Now;

            if (employer.Id != 0)
            {
                await _database!.UpdateAsync(employer);
                return employer.Id;
            }
            else
            {
                employer.CreatedAt = DateTime.Now;
                return await _database!.InsertAsync(employer);
            }
        }

        /// <summary>
        /// Delete employer (soft delete)
        /// </summary>
        public async Task<int> DeleteEmployerAsync(Employer employer)
        {
            await InitAsync();
            employer.IsActive = false;
            employer.UpdatedAt = DateTime.Now;
            return await _database!.UpdateAsync(employer);
        }

        /// <summary>
        /// 创建示例雇主数据（用于测试）
        /// </summary>
        private async Task CreateSampleEmployersAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("DatabaseService: 创建示例雇主数据");

                var sampleEmployers = new List<Employer>
                {
                    new Employer
                    {
                        Name = "ABC Restaurant",
                        ContactInfo = "manager@abc-restaurant.com",
                        HourlyRate = 25.50m,
                        OvertimeMultiplier = 1.5m,
                        PaymentCycleDays = 14,
                        Color = "#10B981",
                        WorkLocation = "123 Main St, Sydney",
                        Notes = "Fine dining restaurant",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Employer
                    {
                        Name = "Tech Solutions Ltd",
                        ContactInfo = "hr@techsolutions.com.au",
                        HourlyRate = 35.00m,
                        OvertimeMultiplier = 2.0m,
                        PaymentCycleDays = 30,
                        Color = "#3B82F6",
                        WorkLocation = "456 Business Ave, Melbourne",
                        Notes = "IT consulting company",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Employer
                    {
                        Name = "Green Garden Cafe",
                        ContactInfo = "info@greengarden.com.au",
                        HourlyRate = 22.00m,
                        OvertimeMultiplier = 1.5m,
                        PaymentCycleDays = 7,
                        Color = "#F59E0B",
                        WorkLocation = "789 Park Rd, Brisbane",
                        Notes = "Organic cafe and bakery",
                        IsActive = true,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    }
                };

                foreach (var employer in sampleEmployers)
                {
                    await _database!.InsertAsync(employer);
                    System.Diagnostics.Debug.WriteLine($"DatabaseService: 创建示例雇主 - {employer.Name}");
                }

                System.Diagnostics.Debug.WriteLine($"DatabaseService: 成功创建 {sampleEmployers.Count} 个示例雇主");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseService: 创建示例雇主数据失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 创建示例支付记录数据（用于测试）
        /// </summary>
        private async Task CreateSamplePaymentRecordsAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("DatabaseService: 创建示例支付记录数据");

                // 获取雇主列表
                var employers = await _database!.Table<Employer>().Where(e => e.IsActive).ToListAsync();
                if (!employers.Any()) return;

                var samplePayments = new List<PaymentRecord>();
                var random = new Random();
                var currentDate = DateTime.Now;

                // 为每个雇主创建过去3个月的支付记录
                foreach (var employer in employers)
                {
                    for (int monthOffset = 0; monthOffset < 3; monthOffset++)
                    {
                        var periodStart = currentDate.AddMonths(-monthOffset).AddDays(-currentDate.Day + 1); // 月初
                        var periodEnd = periodStart.AddMonths(1).AddDays(-1); // 月末

                        // 随机生成工作小时数
                        var regularHours = random.Next(120, 180); // 120-180小时/月
                        var overtimeHours = random.Next(0, 20); // 0-20加班小时
                        var totalHours = regularHours + overtimeHours;

                        // 计算薪资
                        var baseAmount = (decimal)regularHours * employer.HourlyRate;
                        var overtimeAmount = (decimal)overtimeHours * employer.HourlyRate * employer.OvertimeMultiplier;
                        var totalAmount = baseAmount + overtimeAmount;

                        // 随机确定支付状态
                        var status = monthOffset == 0 ? PaymentStatus.Pending :
                                   (random.Next(0, 10) < 8 ? PaymentStatus.Paid : PaymentStatus.Pending);

                        var paymentRecord = new PaymentRecord
                        {
                            EmployerId = employer.Id,
                            PeriodStart = periodStart,
                            PeriodEnd = periodEnd,
                            TotalHours = totalHours,
                            RegularHours = regularHours,
                            OvertimeHours = overtimeHours,
                            BaseAmount = baseAmount,
                            OvertimeAmount = overtimeAmount,
                            TotalAmount = totalAmount,
                            Status = status,
                            ExpectedPaymentDate = periodEnd.AddDays(employer.PaymentCycleDays),
                            ActualPaymentDate = status == PaymentStatus.Paid ? periodEnd.AddDays(employer.PaymentCycleDays + random.Next(-2, 5)) : null,
                            PaymentMethod = status == PaymentStatus.Paid ? "Bank Transfer" : null,
                            Notes = $"Monthly payment for {employer.Name}",
                            CreatedAt = periodEnd,
                            UpdatedAt = DateTime.Now
                        };

                        samplePayments.Add(paymentRecord);
                    }
                }

                // 批量插入支付记录
                foreach (var payment in samplePayments)
                {
                    await _database!.InsertAsync(payment);
                }

                System.Diagnostics.Debug.WriteLine($"DatabaseService: 成功创建 {samplePayments.Count} 个示例支付记录");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"DatabaseService: 创建示例支付记录数据失败 - {ex.Message}");
            }
        }

        #endregion

        #region PaymentRecord Methods

        /// <summary>
        /// 获取所有支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetPaymentRecordsAsync()
        {
            await InitAsync();
            return await _database!.Table<PaymentRecord>().ToListAsync();
        }

        /// <summary>
        /// 根据雇主ID获取支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetPaymentRecordsByEmployerAsync(int employerId)
        {
            await InitAsync();
            return await _database!.Table<PaymentRecord>()
                .Where(p => p.EmployerId == employerId)
                .OrderByDescending(p => p.PeriodEnd)
                .ToListAsync();
        }

        /// <summary>
        /// 获取指定时间段的支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetPaymentRecordsByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            return await _database!.Table<PaymentRecord>()
                .Where(p => p.PeriodStart >= startDate && p.PeriodEnd <= endDate)
                .OrderByDescending(p => p.PeriodEnd)
                .ToListAsync();
        }

        /// <summary>
        /// 获取本周的支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetWeeklyPaymentRecordsAsync()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(6);
            return await GetPaymentRecordsByPeriodAsync(startOfWeek, endOfWeek);
        }

        /// <summary>
        /// 获取本月的支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetMonthlyPaymentRecordsAsync()
        {
            var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            return await GetPaymentRecordsByPeriodAsync(startOfMonth, endOfMonth);
        }

        /// <summary>
        /// 获取近5年的年度收入统计
        /// </summary>
        public async Task<Dictionary<int, decimal>> GetYearlyIncomeAsync()
        {
            await InitAsync();
            var fiveYearsAgo = DateTime.Today.AddYears(-5);

            var records = await _database!.Table<PaymentRecord>()
                .Where(p => p.Status == PaymentStatus.Paid && p.ActualPaymentDate >= fiveYearsAgo)
                .ToListAsync();

            return records
                .GroupBy(p => p.ActualPaymentDate?.Year ?? p.PeriodEnd.Year)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.TotalAmount));
        }

        /// <summary>
        /// 获取待确认的支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetPendingPaymentRecordsAsync()
        {
            await InitAsync();
            return await _database!.Table<PaymentRecord>()
                .Where(p => p.Status == PaymentStatus.Pending)
                .OrderBy(p => p.ExpectedPaymentDate)
                .ToListAsync();
        }

        /// <summary>
        /// 确认支付记录
        /// </summary>
        public async Task<int> ConfirmPaymentAsync(PaymentRecord payment)
        {
            await InitAsync();
            payment.Status = PaymentStatus.Paid;
            payment.ActualPaymentDate = DateTime.Now;
            payment.UpdatedAt = DateTime.Now;
            return await _database!.UpdateAsync(payment);
        }

        /// <summary>
        /// 保存支付记录
        /// </summary>
        public async Task<int> SavePaymentRecordAsync(PaymentRecord payment)
        {
            await InitAsync();
            payment.UpdatedAt = DateTime.Now;

            if (payment.Id != 0)
            {
                return await _database!.UpdateAsync(payment);
            }
            else
            {
                payment.CreatedAt = DateTime.Now;
                return await _database!.InsertAsync(payment);
            }
        }

        /// <summary>
        /// 更新支付记录
        /// </summary>
        public async Task<int> UpdatePaymentRecordAsync(PaymentRecord payment)
        {
            await InitAsync();
            payment.UpdatedAt = DateTime.Now;
            return await _database!.UpdateAsync(payment);
        }

        /// <summary>
        /// 计算总确认收入
        /// </summary>
        public async Task<decimal> GetTotalConfirmedIncomeAsync()
        {
            await InitAsync();
            var confirmedRecords = await _database!.Table<PaymentRecord>()
                .Where(p => p.Status == PaymentStatus.Paid)
                .ToListAsync();

            return confirmedRecords.Sum(p => p.TotalAmount);
        }

        /// <summary>
        /// 计算指定时间段的确认收入
        /// </summary>
        public async Task<decimal> GetConfirmedIncomeByPeriodAsync(DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            var records = await _database!.Table<PaymentRecord>()
                .Where(p => p.Status == PaymentStatus.Paid &&
                           p.ActualPaymentDate >= startDate &&
                           p.ActualPaymentDate <= endDate)
                .ToListAsync();

            return records.Sum(p => p.TotalAmount);
        }

        #endregion

        #region 批量操作方法

        /// <summary>
        /// 批量保存班次
        /// </summary>
        public async Task<int> SaveShiftsBatchAsync(List<Shift> shifts)
        {
            await InitAsync();
            var result = 0;

            await _database!.RunInTransactionAsync(tran =>
            {
                foreach (var shift in shifts)
                {
                    shift.UpdatedAt = DateTime.Now;
                    if (shift.Id != 0)
                    {
                        tran.Update(shift);
                    }
                    else
                    {
                        shift.CreatedAt = DateTime.Now;
                        tran.Insert(shift);
                    }
                    result++;
                }
            });

            return result;
        }

        /// <summary>
        /// 批量删除工作记录
        /// </summary>
        public async Task<int> DeleteWorkRecordsBatchAsync(List<int> workRecordIds)
        {
            await InitAsync();
            var result = 0;

            await _database!.RunInTransactionAsync(tran =>
            {
                foreach (var id in workRecordIds)
                {
                    tran.Delete<WorkRecord>(id);
                    result++;
                }
            });

            return result;
        }

        /// <summary>
        /// 批量更新支付状态
        /// </summary>
        public async Task<int> UpdatePaymentStatusBatchAsync(List<PaymentRecord> payments)
        {
            await InitAsync();
            var result = 0;

            await _database!.RunInTransactionAsync(tran =>
            {
                foreach (var payment in payments)
                {
                    payment.UpdatedAt = DateTime.Now;
                    tran.Update(payment);
                    result++;
                }
            });

            return result;
        }

        /// <summary>
        /// 批量保存雇主
        /// </summary>
        public async Task<int> SaveEmployersBatchAsync(List<Employer> employers)
        {
            await InitAsync();
            var result = 0;

            await _database!.RunInTransactionAsync(tran =>
            {
                foreach (var employer in employers)
                {
                    employer.UpdatedAt = DateTime.Now;
                    if (employer.Id != 0)
                    {
                        tran.Update(employer);
                    }
                    else
                    {
                        employer.CreatedAt = DateTime.Now;
                        tran.Insert(employer);
                    }
                    result++;
                }
            });

            return result;
        }

        #endregion

        #region Shift Operations

        /// <summary>
        /// 获取指定日期范围的班次
        /// </summary>
        public async Task<List<Shift>> GetShiftsAsync(DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            return await _database!.Table<Shift>()
                .Where(s => s.StartTime >= startDate && s.StartTime <= endDate)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        /// <summary>
        /// 获取今日班次
        /// </summary>
        public async Task<List<Shift>> GetTodayShiftsAsync()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            return await GetShiftsAsync(today, tomorrow);
        }

        /// <summary>
        /// 根据雇主获取班次
        /// </summary>
        public async Task<List<Shift>> GetShiftsByEmployerAsync(int employerId)
        {
            await InitAsync();
            return await _database!.Table<Shift>()
                .Where(s => s.EmployerId == employerId)
                .OrderBy(s => s.StartTime)
                .ToListAsync();
        }

        /// <summary>
        /// 保存班次
        /// </summary>
        public async Task<int> SaveShiftAsync(Shift shift)
        {
            await InitAsync();
            shift.UpdatedAt = DateTime.Now;

            if (shift.Id != 0)
            {
                await _database!.UpdateAsync(shift);
                return shift.Id;
            }
            else
            {
                shift.CreatedAt = DateTime.Now;
                return await _database!.InsertAsync(shift);
            }
        }

        /// <summary>
        /// 删除班次
        /// </summary>
        public async Task<int> DeleteShiftAsync(Shift shift)
        {
            await InitAsync();
            return await _database!.DeleteAsync(shift);
        }

        /// <summary>
        /// 检查班次冲突
        /// </summary>
        public async Task<List<Shift>> GetConflictingShiftsAsync(Shift shift)
        {
            await InitAsync();
            var allShifts = await _database!.Table<Shift>()
                .Where(s => s.Id != shift.Id && s.Status != ShiftStatus.Cancelled)
                .ToListAsync();

            return allShifts.Where(s => shift.ConflictsWith(s)).ToList();
        }

        #endregion

        #region WorkRecord Operations

        /// <summary>
        /// 根据班次获取工作记录
        /// </summary>
        public async Task<WorkRecord?> GetWorkRecordByShiftAsync(int shiftId)
        {
            await InitAsync();
            return await _database!.Table<WorkRecord>()
                .Where(w => w.ShiftId == shiftId)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// 保存工作记录
        /// </summary>
        public async Task<int> SaveWorkRecordAsync(WorkRecord workRecord)
        {
            await InitAsync();
            workRecord.UpdatedAt = DateTime.Now;

            if (workRecord.Id != 0)
            {
                await _database!.UpdateAsync(workRecord);
                return workRecord.Id;
            }
            else
            {
                workRecord.CreatedAt = DateTime.Now;
                return await _database!.InsertAsync(workRecord);
            }
        }

        /// <summary>
        /// 获取所有工作记录
        /// </summary>
        public async Task<List<WorkRecord>> GetWorkRecordsAsync()
        {
            await InitAsync();
            return await _database!.Table<WorkRecord>()
                .OrderByDescending(w => w.ClockInTime)
                .ToListAsync();
        }

        /// <summary>
        /// 根据ID获取班次
        /// </summary>
        public async Task<Shift?> GetShiftByIdAsync(int shiftId)
        {
            await InitAsync();
            return await _database!.Table<Shift>()
                .Where(s => s.Id == shiftId)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// 删除工作记录
        /// </summary>
        public async Task<int> DeleteWorkRecordAsync(int workRecordId)
        {
            await InitAsync();
            return await _database!.DeleteAsync<WorkRecord>(workRecordId);
        }

        #endregion

        #region 复杂查询方法

        /// <summary>
        /// 获取工作记录及关联的班次和雇主信息
        /// </summary>
        public async Task<List<WorkRecordWithDetails>> GetWorkRecordsWithDetailsAsync()
        {
            await InitAsync();
            var query = @"
                SELECT
                    wr.*,
                    s.StartTime as ShiftStartTime,
                    s.EndTime as ShiftEndTime,
                    s.Location as ShiftLocation,
                    s.Description as ShiftDescription,
                    e.Name as EmployerName,
                    e.HourlyRate as EmployerHourlyRate,
                    e.Color as EmployerColor
                FROM WorkRecords wr
                INNER JOIN Shifts s ON wr.ShiftId = s.Id
                INNER JOIN Employers e ON s.EmployerId = e.Id
                ORDER BY wr.ClockInTime DESC";

            var results = await _database!.QueryAsync<WorkRecordWithDetails>(query);
            return results;
        }

        /// <summary>
        /// 获取指定雇主的班次统计
        /// </summary>
        public async Task<ShiftStatistics> GetShiftStatisticsByEmployerAsync(int employerId, DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            var query = @"
                SELECT
                    COUNT(*) as TotalShifts,
                    SUM(CASE WHEN s.Status = 2 THEN 1 ELSE 0 END) as CompletedShifts,
                    SUM(CASE WHEN s.Status = 3 THEN 1 ELSE 0 END) as CancelledShifts,
                    AVG((julianday(s.EndTime) - julianday(s.StartTime)) * 24) as AverageHours,
                    SUM((julianday(s.EndTime) - julianday(s.StartTime)) * 24) as TotalScheduledHours
                FROM Shifts s
                WHERE s.EmployerId = ? AND s.StartTime >= ? AND s.StartTime <= ?";

            var result = await _database!.QueryAsync<ShiftStatistics>(query, employerId, startDate, endDate);
            return result.FirstOrDefault() ?? new ShiftStatistics();
        }

        /// <summary>
        /// 获取逾期支付记录
        /// </summary>
        public async Task<List<PaymentRecord>> GetOverduePaymentsAsync()
        {
            await InitAsync();
            var today = DateTime.Today;
            return await _database!.Table<PaymentRecord>()
                .Where(p => p.Status == PaymentStatus.Pending &&
                           p.ExpectedPaymentDate.HasValue &&
                           p.ExpectedPaymentDate.Value < today)
                .OrderBy(p => p.ExpectedPaymentDate)
                .ToListAsync();
        }

        /// <summary>
        /// 获取指定日期范围的工作记录
        /// </summary>
        public async Task<List<WorkRecord>> GetWorkRecordsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            return await _database!.Table<WorkRecord>()
                .Where(w => w.ClockInTime >= startDate && w.ClockInTime <= endDate)
                .OrderBy(w => w.ClockInTime)
                .ToListAsync();
        }

        #endregion

        #region NotificationRecord Operations

        /// <summary>
        /// 保存通知记录
        /// </summary>
        public async Task<int> SaveNotificationRecordAsync(NotificationRecord notification)
        {
            await InitAsync();
            notification.UpdatedAt = DateTime.Now;

            if (notification.Id != 0)
            {
                return await _database!.UpdateAsync(notification);
            }
            else
            {
                notification.CreatedAt = DateTime.Now;
                return await _database!.InsertAsync(notification);
            }
        }

        /// <summary>
        /// 获取通知记录
        /// </summary>
        public async Task<NotificationRecord?> GetNotificationRecordAsync(int entityId, string entityType, NotificationType type)
        {
            await InitAsync();
            return await _database!.Table<NotificationRecord>()
                .Where(n => n.RelatedEntityId == entityId &&
                           n.RelatedEntityType == entityType &&
                           n.Type == type)
                .FirstOrDefaultAsync();
        }

        /// <summary>
        /// 获取用户的所有通知
        /// </summary>
        public async Task<List<NotificationRecord>> GetUserNotificationsAsync(int? userId = null, int limit = 50)
        {
            await InitAsync();
            var query = _database!.Table<NotificationRecord>();

            if (userId.HasValue)
            {
                query = query.Where(n => n.UserId == userId.Value);
            }

            return await query.OrderByDescending(n => n.CreatedAt)
                .Take(limit)
                .ToListAsync();
        }

        /// <summary>
        /// 标记通知为已读
        /// </summary>
        public async Task<int> MarkNotificationAsReadAsync(int notificationId)
        {
            await InitAsync();
            var notification = await _database!.FindAsync<NotificationRecord>(notificationId);
            if (notification != null)
            {
                notification.Status = NotificationStatus.Read;
                notification.ReadAt = DateTime.Now;
                notification.UpdatedAt = DateTime.Now;
                return await _database!.UpdateAsync(notification);
            }
            return 0;
        }

        #endregion

        #region 统计和聚合方法

        /// <summary>
        /// 获取指定雇主的月度工作时长统计
        /// </summary>
        public async Task<List<MonthlyWorkHours>> GetMonthlyWorkHoursByEmployerAsync(int employerId, int year)
        {
            await InitAsync();
            var query = @"
                SELECT
                    strftime('%m', wr.ClockInTime) as Month,
                    SUM(wr.ActualHours) as TotalHours,
                    COUNT(*) as TotalShifts,
                    AVG(wr.ActualHours) as AverageHours
                FROM WorkRecords wr
                INNER JOIN Shifts s ON wr.ShiftId = s.Id
                WHERE s.EmployerId = ? AND strftime('%Y', wr.ClockInTime) = ?
                GROUP BY strftime('%m', wr.ClockInTime)
                ORDER BY Month";

            var results = await _database!.QueryAsync<MonthlyWorkHours>(query, employerId, year.ToString());
            return results;
        }

        /// <summary>
        /// 获取平均每日工作时长
        /// </summary>
        public async Task<double> GetAverageWorkHoursPerDayAsync(DateTime startDate, DateTime endDate)
        {
            await InitAsync();
            var query = @"
                SELECT AVG(daily_hours) as AverageHours
                FROM (
                    SELECT DATE(wr.ClockInTime) as work_date, SUM(wr.ActualHours) as daily_hours
                    FROM WorkRecords wr
                    WHERE wr.ClockInTime >= ? AND wr.ClockInTime <= ?
                    GROUP BY DATE(wr.ClockInTime)
                ) daily_totals";

            var result = await _database!.ExecuteScalarAsync<double?>(query, startDate, endDate);
            return result ?? 0;
        }

        /// <summary>
        /// 获取表现最佳的雇主（按收入排序）
        /// </summary>
        public async Task<List<TopEmployer>> GetTopPerformingEmployersAsync(int count = 5)
        {
            await InitAsync();
            var query = @"
                SELECT
                    e.Id,
                    e.Name,
                    e.Color,
                    SUM(pr.TotalAmount) as TotalEarnings,
                    COUNT(DISTINCT s.Id) as TotalShifts,
                    SUM(wr.ActualHours) as TotalHours
                FROM Employers e
                LEFT JOIN Shifts s ON e.Id = s.EmployerId
                LEFT JOIN WorkRecords wr ON s.Id = wr.ShiftId
                LEFT JOIN PaymentRecords pr ON e.Id = pr.EmployerId AND pr.Status = 1
                WHERE e.IsActive = 1
                GROUP BY e.Id, e.Name, e.Color
                ORDER BY TotalEarnings DESC
                LIMIT ?";

            var results = await _database!.QueryAsync<TopEmployer>(query, count);
            return results;
        }

        /// <summary>
        /// 获取工作效率指标
        /// </summary>
        public async Task<WorkEfficiencyMetrics> GetWorkEfficiencyMetricsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            await InitAsync();

            var dateFilter = "";
            var parameters = new List<object>();

            if (startDate.HasValue && endDate.HasValue)
            {
                dateFilter = "WHERE wr.ClockInTime >= ? AND wr.ClockInTime <= ?";
                parameters.Add(startDate.Value);
                parameters.Add(endDate.Value);
            }

            var query = $@"
                SELECT
                    COUNT(*) as TotalWorkRecords,
                    SUM(wr.ActualHours) as TotalWorkHours,
                    AVG(wr.ActualHours) as AverageShiftHours,
                    SUM(wr.OvertimeMinutes) / 60.0 as TotalOvertimeHours,
                    SUM(CASE WHEN wr.IsOnTime = 1 THEN 1 ELSE 0 END) * 100.0 / COUNT(*) as OnTimePercentage,
                    AVG(wr.LateMinutes) as AverageLateMinutes,
                    COUNT(DISTINCT DATE(wr.ClockInTime)) as WorkingDays
                FROM WorkRecords wr
                {dateFilter}";

            var result = await _database!.QueryAsync<WorkEfficiencyMetrics>(query, parameters.ToArray());
            return result.FirstOrDefault() ?? new WorkEfficiencyMetrics();
        }

        /// <summary>
        /// 获取收入趋势数据
        /// </summary>
        public async Task<List<IncomeTrend>> GetIncomeTrendAsync(int months = 12)
        {
            await InitAsync();
            var startDate = DateTime.Today.AddMonths(-months);

            var query = @"
                SELECT
                    strftime('%Y-%m', pr.PeriodEnd) as Period,
                    SUM(pr.TotalAmount) as TotalIncome,
                    COUNT(*) as PaymentCount
                FROM PaymentRecords pr
                WHERE pr.Status = 1 AND pr.PeriodEnd >= ?
                GROUP BY strftime('%Y-%m', pr.PeriodEnd)
                ORDER BY Period";

            var results = await _database!.QueryAsync<IncomeTrend>(query, startDate);
            return results;
        }

        #endregion
    }
}
