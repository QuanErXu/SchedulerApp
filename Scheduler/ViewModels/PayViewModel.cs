using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using Scheduler.Models;
using Scheduler.Services;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 工资页面视图模型
    /// </summary>
    public partial class PayViewModel : BaseViewModel, IRecipient<EmployerUpdatedMessage>, IRecipient<LanguageChangedMessage>
    {
        private readonly DatabaseService _databaseService;
        private readonly LocalizationService _localizationService;

        public PayViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _localizationService = LocalizationService.Instance;
            Title = "Pay";

            // 初始化集合 - 使用属性而不是字段
            Employers = new ObservableCollection<Employer>();
            PaymentTodoItems = new ObservableCollection<PaymentTodoItem>();
            YearlyIncomes = new ObservableCollection<YearlyIncomeItem>();

            // 设置默认值
            IsWeeklyView = true;
            CurrentPeriodText = "This Week";

            // 注册消息接收
            WeakReferenceMessenger.Default.Register<EmployerUpdatedMessage>(this);
            WeakReferenceMessenger.Default.Register<LanguageChangedMessage>(this);

            // 添加调试日志
            System.Diagnostics.Debug.WriteLine("PayViewModel: 构造函数完成，Employers集合已初始化");
        }

        #region Observable Properties

        /// <summary>
        /// 雇主列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<Employer> employers;

        /// <summary>
        /// 待确认支付记录（Todo List样式）
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<PaymentTodoItem> paymentTodoItems;

        /// <summary>
        /// 是否为周视图（否则为月视图）
        /// </summary>
        [ObservableProperty]
        private bool isWeeklyView;

        /// <summary>
        /// 当前时间段文本
        /// </summary>
        [ObservableProperty]
        private string currentPeriodText;

        /// <summary>
        /// 当前时间段收入
        /// </summary>
        [ObservableProperty]
        private decimal currentPeriodIncome;

        /// <summary>
        /// 当前时间段工作时长
        /// </summary>
        [ObservableProperty]
        private double currentPeriodHours;

        /// <summary>
        /// 总确认收入
        /// </summary>
        [ObservableProperty]
        private decimal totalConfirmedIncome;

        // 本地化文本属性
        public string EmployerDirectoryText => _localizationService.GetLocalizedString("EmployerDirectory");
        public string NoEmployersFoundText => _localizationService.GetLocalizedString("NoEmployersFoundInPay");
        public string FiveYearIncomeHistoryText => _localizationService.GetLocalizedString("FiveYearIncomeHistory");
        public string PaymentTodoListText => _localizationService.GetLocalizedString("PaymentTodoList");
        public string PendingText => _localizationService.GetLocalizedString("Pending");
        public string ConfirmedText => _localizationService.GetLocalizedString("Confirmed");
        public string TotalIncomeText => _localizationService.GetLocalizedString("TotalIncome");
        public string NoPaymentRecordsText => _localizationService.GetLocalizedString("NoPaymentRecords");
        public string ToggleText => _localizationService.GetLocalizedString("Toggle");

        /// <summary>
        /// 近5年收入数据
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<YearlyIncomeItem> yearlyIncomes;

        /// <summary>
        /// 已确认支付记录数量
        /// </summary>
        [ObservableProperty]
        private int confirmedCount;

        /// <summary>
        /// 待确认记录数量
        /// </summary>
        [ObservableProperty]
        private int pendingCount;

        #endregion

        #region Commands

        /// <summary>
        /// 页面加载命令
        /// </summary>
        [RelayCommand]
        private async Task LoadDataAsync()
        {
            System.Diagnostics.Debug.WriteLine("PayViewModel: 开始加载所有数据");

            await SafeExecuteAsync(async () =>
            {
                // 加载雇主列表
                System.Diagnostics.Debug.WriteLine("PayViewModel: 准备加载雇主列表");
                await LoadEmployersAsync();

                // 加载当前时间段收入
                await LoadCurrentPeriodIncomeAsync();

                // 加载年度收入统计
                await LoadYearlyIncomeAsync();

                // 加载待确认支付记录
                await LoadPaymentTodoItemsAsync();

                // 计算总确认收入
                await LoadTotalConfirmedIncomeAsync();

                System.Diagnostics.Debug.WriteLine("PayViewModel: 所有数据加载完成");
            });
        }

        /// <summary>
        /// 切换周/月视图命令
        /// </summary>
        [RelayCommand]
        private async Task TogglePeriodViewAsync()
        {
            IsWeeklyView = !IsWeeklyView;
            CurrentPeriodText = IsWeeklyView ? "This Week" : "This Month";
            await LoadCurrentPeriodIncomeAsync();
        }

        /// <summary>
        /// 切换支付确认状态命令
        /// </summary>
        [RelayCommand]
        private async Task TogglePaymentConfirmationAsync(PaymentTodoItem todoItem)
        {
            if (todoItem == null) return;

            await SafeExecuteAsync(async () =>
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 切换支付确认状态 - {todoItem.EmployerName}, 当前状态: {todoItem.IsConfirmed}");

                if (!todoItem.IsConfirmed)
                {
                    // 确认支付
                    await _databaseService.ConfirmPaymentAsync(todoItem.PaymentRecord);
                    todoItem.IsConfirmed = true;
                    System.Diagnostics.Debug.WriteLine($"PayViewModel: 支付已确认 - {todoItem.EmployerName}");

                    // 发送支付记录更新消息
                    WeakReferenceMessenger.Default.Send(new PaymentRecordUpdatedMessage
                    {
                        PaymentRecordId = todoItem.PaymentRecord.Id,
                        Action = "Confirmed"
                    });
                }
                else
                {
                    // 取消确认
                    todoItem.PaymentRecord.Status = PaymentStatus.Pending;
                    todoItem.PaymentRecord.ActualPaymentDate = null;
                    await _databaseService.UpdatePaymentRecordAsync(todoItem.PaymentRecord);
                    todoItem.IsConfirmed = false;
                    System.Diagnostics.Debug.WriteLine($"PayViewModel: 支付确认已取消 - {todoItem.EmployerName}");

                    // 发送支付记录更新消息
                    WeakReferenceMessenger.Default.Send(new PaymentRecordUpdatedMessage
                    {
                        PaymentRecordId = todoItem.PaymentRecord.Id,
                        Action = "Cancelled"
                    });
                }

                // 更新统计数据
                await LoadTotalConfirmedIncomeAsync();
                await LoadCurrentPeriodIncomeAsync();
                UpdateConfirmedCount();

                System.Diagnostics.Debug.WriteLine($"PayViewModel: 统计数据已更新");
            });
        }

        /// <summary>
        /// 刷新数据命令
        /// </summary>
        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadDataAsync();
            IsRefreshing = false;
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 加载雇主列表
        /// </summary>
        private async Task LoadEmployersAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("PayViewModel: 开始加载雇主列表");

                var employers = await _databaseService.GetEmployersAsync();
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 从数据库获取到 {employers.Count} 个雇主");

                // 确保在UI线程上更新集合
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    Employers.Clear();
                    foreach (var employer in employers)
                    {
                        Employers.Add(employer);
                        System.Diagnostics.Debug.WriteLine($"PayViewModel: 添加雇主 - {employer.Name}, 时薪: ${employer.HourlyRate:F2}");
                    }

                    System.Diagnostics.Debug.WriteLine($"PayViewModel: 雇主列表更新完成，当前集合数量: {Employers.Count}");

                    // 通知UI更新
                    OnPropertyChanged(nameof(Employers));
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 加载雇主列表失败 - {ex.Message}");
                await ShowErrorAsync("加载失败", $"无法加载雇主信息: {ex.Message}");
            }
        }

        /// <summary>
        /// 加载当前时间段收入
        /// </summary>
        private async Task LoadCurrentPeriodIncomeAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 开始加载{(IsWeeklyView ? "周" : "月")}收入数据");

                var records = IsWeeklyView
                    ? await _databaseService.GetWeeklyPaymentRecordsAsync()
                    : await _databaseService.GetMonthlyPaymentRecordsAsync();

                System.Diagnostics.Debug.WriteLine($"PayViewModel: 获取到 {records.Count} 条支付记录");

                // 只计算已确认的收入
                var confirmedRecords = records.Where(r => r.Status == PaymentStatus.Paid).ToList();
                CurrentPeriodIncome = confirmedRecords.Sum(r => r.TotalAmount);
                CurrentPeriodHours = confirmedRecords.Sum(r => r.TotalHours);

                System.Diagnostics.Debug.WriteLine($"PayViewModel: 已确认收入: ${CurrentPeriodIncome:F2}, 工作小时: {CurrentPeriodHours:F1}");

                // 更新时间段文本
                CurrentPeriodText = IsWeeklyView ? "This Week" : "This Month";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 加载当前时间段收入失败 - {ex.Message}");
                CurrentPeriodIncome = 0;
                CurrentPeriodHours = 0;
            }
        }

        /// <summary>
        /// 加载年度收入统计
        /// </summary>
        private async Task LoadYearlyIncomeAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("PayViewModel: 开始加载年度收入统计");

                var yearlyData = await _databaseService.GetYearlyIncomeAsync();

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    YearlyIncomes.Clear();

                    foreach (var item in yearlyData.OrderByDescending(x => x.Key))
                    {
                        YearlyIncomes.Add(new YearlyIncomeItem
                        {
                            Year = item.Key,
                            Income = item.Value
                        });
                        System.Diagnostics.Debug.WriteLine($"PayViewModel: 年度收入 {item.Key}: ${item.Value:F2}");
                    }

                    System.Diagnostics.Debug.WriteLine($"PayViewModel: 年度收入统计加载完成，共 {YearlyIncomes.Count} 年数据");
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 加载年度收入统计失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 加载支付Todo项目
        /// </summary>
        private async Task LoadPaymentTodoItemsAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("PayViewModel: 开始加载支付Todo项目");

                var allPayments = await _databaseService.GetPaymentRecordsAsync();
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 获取到 {allPayments.Count} 条支付记录");

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    PaymentTodoItems.Clear();

                    foreach (var payment in allPayments.OrderByDescending(p => p.PeriodEnd))
                    {
                        var todoItem = new PaymentTodoItem
                        {
                            PaymentRecord = payment,
                            IsConfirmed = payment.Status == PaymentStatus.Paid,
                            EmployerName = GetEmployerName(payment.EmployerId)
                        };
                        PaymentTodoItems.Add(todoItem);

                        System.Diagnostics.Debug.WriteLine($"PayViewModel: 添加Todo项目 - {todoItem.EmployerName}, ${payment.TotalAmount:F2}, 状态: {payment.Status}");
                    }

                    UpdateConfirmedCount();
                    System.Diagnostics.Debug.WriteLine($"PayViewModel: 支付Todo项目加载完成，共 {PaymentTodoItems.Count} 项");
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 加载支付Todo项目失败 - {ex.Message}");
            }
        }

        /// <summary>
        /// 更新确认数量统计
        /// </summary>
        private void UpdateConfirmedCount()
        {
            PendingCount = PaymentTodoItems.Count(x => !x.IsConfirmed);
            ConfirmedCount = PaymentTodoItems.Count(x => x.IsConfirmed);
        }

        /// <summary>
        /// 加载总确认收入
        /// </summary>
        private async Task LoadTotalConfirmedIncomeAsync()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("PayViewModel: 开始加载总确认收入");

                TotalConfirmedIncome = await _databaseService.GetTotalConfirmedIncomeAsync();

                System.Diagnostics.Debug.WriteLine($"PayViewModel: 总确认收入: ${TotalConfirmedIncome:F2}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"PayViewModel: 加载总确认收入失败 - {ex.Message}");
                TotalConfirmedIncome = 0;
            }
        }

        /// <summary>
        /// 根据雇主ID获取雇主名称
        /// </summary>
        private string GetEmployerName(int employerId)
        {
            var employer = Employers.FirstOrDefault(e => e.Id == employerId);
            return employer?.Name ?? _localizationService.GetLocalizedString("UnknownEmployer");
        }

        /// <summary>
        /// 接收雇主更新消息
        /// </summary>
        public void Receive(EmployerUpdatedMessage message)
        {
            System.Diagnostics.Debug.WriteLine("PayViewModel: 收到雇主更新消息，重新加载雇主列表");
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                await LoadEmployersAsync();
            });
        }

        /// <summary>
        /// 接收语言更改消息
        /// </summary>
        public void Receive(LanguageChangedMessage message)
        {
            // 语言更改时，重新加载数据以更新本地化文本
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // 通知所有本地化文本属性更改
                OnPropertyChanged(nameof(EmployerDirectoryText));
                OnPropertyChanged(nameof(NoEmployersFoundText));
                OnPropertyChanged(nameof(FiveYearIncomeHistoryText));
                OnPropertyChanged(nameof(PaymentTodoListText));
                OnPropertyChanged(nameof(PendingText));
                OnPropertyChanged(nameof(ConfirmedText));
                OnPropertyChanged(nameof(TotalIncomeText));
                OnPropertyChanged(nameof(NoPaymentRecordsText));
                OnPropertyChanged(nameof(ToggleText));

                await LoadDataAsync();
            });
        }

        #endregion
    }

    /// <summary>
    /// 年度收入项目
    /// </summary>
    public class YearlyIncomeItem
    {
        public int Year { get; set; }
        public decimal Income { get; set; }
        public string DisplayText => $"{Year}: ${Income:F2}";
    }

    /// <summary>
    /// 支付Todo项目（用于Todo List样式显示）
    /// </summary>
    public partial class PaymentTodoItem : ObservableObject
    {
        /// <summary>
        /// 支付记录
        /// </summary>
        public PaymentRecord PaymentRecord { get; set; } = new();

        /// <summary>
        /// 是否已确认
        /// </summary>
        [ObservableProperty]
        private bool isConfirmed;

        /// <summary>
        /// 雇主名称
        /// </summary>
        public string EmployerName { get; set; } = string.Empty;

        /// <summary>
        /// 显示文本
        /// </summary>
        public string DisplayText => $"${PaymentRecord.TotalAmount:F2} - {EmployerName}";

        /// <summary>
        /// 时间段文本
        /// </summary>
        public string PeriodText => $"{PaymentRecord.PeriodStart:MMM dd} - {PaymentRecord.PeriodEnd:MMM dd}";

        /// <summary>
        /// 工作时长文本
        /// </summary>
        public string HoursText => $"{PaymentRecord.TotalHours:F1} hours";

        /// <summary>
        /// 项目样式（已确认的项目显示为划线效果）
        /// </summary>
        public TextDecorations TextDecoration => IsConfirmed ? TextDecorations.Strikethrough : TextDecorations.None;

        /// <summary>
        /// 文本颜色（已确认的项目显示为灰色）
        /// </summary>
        public Color TextColor => IsConfirmed ? Colors.Gray : Colors.Black;

        /// <summary>
        /// 背景颜色
        /// </summary>
        public Color BackgroundColor => IsConfirmed ? Color.FromArgb("#F5F5F5") : Colors.White;

        /// <summary>
        /// 状态文本
        /// </summary>
        public string StatusText => IsConfirmed ? "✓ Paid" : "⏳ Pending";
    }
}
