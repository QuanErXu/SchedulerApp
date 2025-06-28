using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 工资计算服务
    /// </summary>
    public class PayrollService
    {
        private readonly DatabaseService _databaseService;

        public PayrollService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// 计算指定雇主和时间段的工资
        /// </summary>
        public async Task<PaymentRecord> CalculatePaymentAsync(int employerId, DateTime periodStart, DateTime periodEnd)
        {
            var employer = await _databaseService.GetEmployerAsync(employerId);
            if (employer == null)
                throw new ArgumentException($"雇主ID {employerId} 不存在");

            // 获取该时间段内的所有工作记录
            var workRecords = await GetWorkRecordsForPeriodAsync(employerId, periodStart, periodEnd);

            var payment = new PaymentRecord
            {
                EmployerId = employerId,
                PeriodStart = periodStart,
                PeriodEnd = periodEnd,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            // 计算工作时长
            var (regularHours, overtimeHours) = CalculateHours(workRecords);
            payment.RegularHours = regularHours;
            payment.OvertimeHours = overtimeHours;
            payment.TotalHours = regularHours + overtimeHours;

            // 计算工资
            payment.BaseAmount = (decimal)regularHours * employer.HourlyRate;
            payment.OvertimeAmount = (decimal)overtimeHours * employer.HourlyRate * employer.OvertimeMultiplier;
            payment.TotalAmount = payment.BaseAmount + payment.OvertimeAmount + payment.BonusAmount - payment.DeductionAmount;

            // 设置预期支付日期
            payment.ExpectedPaymentDate = periodEnd.AddDays(employer.PaymentCycleDays);

            return payment;
        }

        /// <summary>
        /// 计算加班费
        /// </summary>
        public async Task<decimal> CalculateOvertimePayAsync(WorkRecord record, Employer employer)
        {
            if (record.OvertimeMinutes <= 0)
                return 0;

            var overtimeHours = record.OvertimeMinutes / 60.0;
            return (decimal)overtimeHours * employer.HourlyRate * employer.OvertimeMultiplier;
        }

        /// <summary>
        /// 生成月度工资单
        /// </summary>
        public async Task<List<PaymentRecord>> GenerateMonthlyPayrollAsync(int year, int month)
        {
            var startDate = new DateTime(year, month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var employers = await _databaseService.GetEmployersAsync();
            var paymentRecords = new List<PaymentRecord>();

            foreach (var employer in employers)
            {
                try
                {
                    var payment = await CalculatePaymentAsync(employer.Id, startDate, endDate);
                    
                    // 只有工作时长大于0的才生成支付记录
                    if (payment.TotalHours > 0)
                    {
                        await _databaseService.SavePaymentRecordAsync(payment);
                        paymentRecords.Add(payment);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"为雇主 {employer.Name} 生成工资单失败: {ex.Message}");
                }
            }

            return paymentRecords;
        }

        /// <summary>
        /// 验证工资计算结果
        /// </summary>
        public async Task<PayrollValidationResult> ValidatePaymentAsync(PaymentRecord payment)
        {
            var result = new PayrollValidationResult { IsValid = true };

            // 验证基本数据
            if (payment.TotalHours < 0)
            {
                result.IsValid = false;
                result.Errors.Add("总工作时长不能为负数");
            }

            if (payment.TotalAmount < 0)
            {
                result.IsValid = false;
                result.Errors.Add("总金额不能为负数");
            }

            // 验证时间段合理性
            if (payment.PeriodStart >= payment.PeriodEnd)
            {
                result.IsValid = false;
                result.Errors.Add("开始日期必须早于结束日期");
            }

            // 验证雇主存在性
            var employer = await _databaseService.GetEmployerAsync(payment.EmployerId);
            if (employer == null)
            {
                result.IsValid = false;
                result.Errors.Add($"雇主ID {payment.EmployerId} 不存在");
            }

            // 验证工作时长合理性（每天不超过24小时）
            var dayCount = (payment.PeriodEnd - payment.PeriodStart).Days + 1;
            var maxPossibleHours = dayCount * 24;
            if (payment.TotalHours > maxPossibleHours)
            {
                result.IsValid = false;
                result.Errors.Add($"工作时长 {payment.TotalHours:F1} 小时超过了最大可能时长 {maxPossibleHours} 小时");
            }

            return result;
        }

        /// <summary>
        /// 获取指定时间段的工作记录
        /// </summary>
        private async Task<List<WorkRecord>> GetWorkRecordsForPeriodAsync(int employerId, DateTime start, DateTime end)
        {
            var shifts = await _databaseService.GetShiftsByEmployerAsync(employerId);
            var periodShifts = shifts.Where(s => s.StartTime >= start && s.StartTime <= end).ToList();

            var workRecords = new List<WorkRecord>();
            foreach (var shift in periodShifts)
            {
                var workRecord = await _databaseService.GetWorkRecordByShiftAsync(shift.Id);
                if (workRecord != null && workRecord.IsCompleted)
                {
                    workRecords.Add(workRecord);
                }
            }

            return workRecords;
        }

        /// <summary>
        /// 计算常规工时和加班工时
        /// </summary>
        private (double regularHours, double overtimeHours) CalculateHours(List<WorkRecord> workRecords)
        {
            double totalRegularHours = 0;
            double totalOvertimeHours = 0;

            foreach (var record in workRecords)
            {
                var workHours = record.FinalHours;
                var overtimeHours = record.OvertimeMinutes / 60.0;

                totalRegularHours += Math.Max(0, workHours - overtimeHours);
                totalOvertimeHours += overtimeHours;
            }

            return (totalRegularHours, totalOvertimeHours);
        }
    }


}
