using Plugin.LocalNotification;
using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 通知服务
    /// </summary>
    public class NotificationService
    {
        private readonly DatabaseService _databaseService;

        public NotificationService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// 安排班次提醒
        /// </summary>
        public async Task ScheduleShiftReminderAsync(Shift shift)
        {
            try
            {
                var employer = await _databaseService.GetEmployerAsync(shift.EmployerId);
                if (employer == null) return;

                // 提前15分钟提醒
                var reminderTime = shift.StartTime.AddMinutes(-15);
                
                if (reminderTime > DateTime.Now)
                {
                    var notification = new NotificationRequest
                    {
                        NotificationId = GenerateNotificationId(shift.Id, "shift_reminder"),
                        Title = "工作提醒",
                        Subtitle = employer.Name,
                        Description = $"您的班次将在15分钟后开始\n时间: {shift.StartTime:HH:mm} - {shift.EndTime:HH:mm}\n地点: {shift.Location}",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = reminderTime
                        }
                    };

                    await LocalNotificationCenter.Current.Show(notification);

                    // 记录通知
                    await SaveNotificationRecordAsync(new NotificationRecord
                    {
                        Type = NotificationType.WorkReminder,
                        Title = notification.Title,
                        Message = notification.Description,
                        ScheduledAt = reminderTime,
                        RelatedEntityId = shift.Id,
                        RelatedEntityType = "Shift"
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"安排班次提醒失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送支付到期通知
        /// </summary>
        public async Task SendPaymentDueNotificationAsync(PaymentRecord payment)
        {
            try
            {
                var employer = await _databaseService.GetEmployerAsync(payment.EmployerId);
                if (employer == null) return;

                var notification = new NotificationRequest
                {
                    NotificationId = GenerateNotificationId(payment.Id, "payment_due"),
                    Title = "支付提醒",
                    Subtitle = employer.Name,
                    Description = $"工资支付已到期\n金额: ${payment.TotalAmount:F2}\n期间: {payment.PeriodStart:MM/dd} - {payment.PeriodEnd:MM/dd}",
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now
                    }
                };

                await LocalNotificationCenter.Current.Show(notification);

                // 记录通知
                await SaveNotificationRecordAsync(new NotificationRecord
                {
                    Type = NotificationType.PaymentDue,
                    Title = notification.Title,
                    Message = notification.Description,
                    ScheduledAt = DateTime.Now,
                    SentAt = DateTime.Now,
                    Status = NotificationStatus.Sent,
                    RelatedEntityId = payment.Id,
                    RelatedEntityType = "PaymentRecord"
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"发送支付通知失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送休息提醒
        /// </summary>
        public async Task SendBreakReminderAsync(WorkRecord activeRecord)
        {
            try
            {
                if (!activeRecord.ClockInTime.HasValue) return;

                var workDuration = DateTime.Now - activeRecord.ClockInTime.Value;
                
                // 工作2小时后提醒休息
                if (workDuration.TotalHours >= 2)
                {
                    var notification = new NotificationRequest
                    {
                        NotificationId = GenerateNotificationId(activeRecord.Id, "break_reminder"),
                        Title = "休息提醒",
                        Subtitle = "该休息一下了",
                        Description = $"您已连续工作 {workDuration.Hours} 小时 {workDuration.Minutes} 分钟，建议休息一下",
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Now
                        }
                    };

                    await LocalNotificationCenter.Current.Show(notification);

                    // 记录通知
                    await SaveNotificationRecordAsync(new NotificationRecord
                    {
                        Type = NotificationType.BreakReminder,
                        Title = notification.Title,
                        Message = notification.Description,
                        ScheduledAt = DateTime.Now,
                        SentAt = DateTime.Now,
                        Status = NotificationStatus.Sent,
                        RelatedEntityId = activeRecord.Id,
                        RelatedEntityType = "WorkRecord"
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"发送休息提醒失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 发送班次冲突通知
        /// </summary>
        public async Task SendShiftConflictNotificationAsync(List<ShiftConflict> conflicts)
        {
            try
            {
                if (!conflicts.Any()) return;

                var notification = new NotificationRequest
                {
                    NotificationId = GenerateNotificationId(0, "shift_conflict"),
                    Title = "班次冲突警告",
                    Subtitle = $"检测到 {conflicts.Count} 个冲突",
                    Description = "您的班次安排存在时间冲突，请检查并调整",
                    Schedule = new NotificationRequestSchedule
                    {
                        NotifyTime = DateTime.Now
                    }
                };

                await LocalNotificationCenter.Current.Show(notification);

                // 记录通知
                await SaveNotificationRecordAsync(new NotificationRecord
                {
                    Type = NotificationType.ShiftConflict,
                    Title = notification.Title,
                    Message = notification.Description,
                    ScheduledAt = DateTime.Now,
                    SentAt = DateTime.Now,
                    Status = NotificationStatus.Sent,
                    AdditionalData = System.Text.Json.JsonSerializer.Serialize(conflicts.Select(c => new { 
                        NewShiftId = c.NewShift.Id, 
                        ConflictingShiftId = c.ConflictingShift.Id,
                        ConflictType = c.ConflictType.ToString()
                    }))
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"发送冲突通知失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 取消通知
        /// </summary>
        public async Task CancelNotificationAsync(int entityId, string notificationType)
        {
            try
            {
                var notificationId = GenerateNotificationId(entityId, notificationType);
                LocalNotificationCenter.Current.Cancel(notificationId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"取消通知失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 检查并发送逾期支付通知
        /// </summary>
        public async Task CheckAndSendOverduePaymentNotificationsAsync()
        {
            try
            {
                var overduePayments = await _databaseService.GetOverduePaymentsAsync();
                
                foreach (var payment in overduePayments)
                {
                    // 检查是否已经发送过通知
                    var existingNotification = await GetNotificationRecordAsync(
                        payment.Id, "PaymentRecord", NotificationType.PaymentDue);
                    
                    if (existingNotification == null)
                    {
                        await SendPaymentDueNotificationAsync(payment);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"检查逾期支付通知失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 生成通知ID
        /// </summary>
        private int GenerateNotificationId(int entityId, string type)
        {
            return $"{entityId}_{type}".GetHashCode();
        }

        /// <summary>
        /// 保存通知记录
        /// </summary>
        private async Task SaveNotificationRecordAsync(NotificationRecord record)
        {
            try
            {
                await _databaseService.SaveNotificationRecordAsync(record);
                System.Diagnostics.Debug.WriteLine($"通知记录已保存: {record.Title}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存通知记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 获取通知记录
        /// </summary>
        private async Task<NotificationRecord?> GetNotificationRecordAsync(int entityId, string entityType, NotificationType type)
        {
            try
            {
                return await _databaseService.GetNotificationRecordAsync(entityId, entityType, type);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取通知记录失败: {ex.Message}");
                return null;
            }
        }
    }
}
