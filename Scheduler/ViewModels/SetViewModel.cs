using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Plugin.LocalNotification;
using Scheduler.Models;
using Scheduler.Services;
using System.Globalization;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 设置页面视图模型
    /// </summary>
    public partial class SetViewModel : BaseViewModel
    {
        private readonly DataValidationService? _validationService;
        private readonly NotificationService? _notificationService;
        private readonly BackupService? _backupService;
        private readonly LocalizationService _localizationService;
        private readonly SettingsChangeTracker _changeTracker;

        public SetViewModel(
            DataValidationService? validationService = null,
            NotificationService? notificationService = null,
            BackupService? backupService = null)
        {
            _validationService = validationService;
            _notificationService = notificationService;
            _backupService = backupService;
            _localizationService = LocalizationService.Instance;
            _changeTracker = new SettingsChangeTracker();

            Title = _localizationService.GetLocalizedString("Settings");
            LoadUserProfile();
            LoadSettings();

            // 监听本地化变更
            _localizationService.PropertyChanged += OnLocalizationChanged;

            // 监听属性变化
            PropertyChanged += OnPropertyChanged;
        }

        /// <summary>
        /// 属性变化事件处理
        /// </summary>
        private async void OnPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // 只有在用户实际修改设置时才处理变更
            if (_changeTracker.UpdateCurrentValue(e.PropertyName ?? string.Empty, GetPropertyValue(e.PropertyName)))
            {
                switch (e.PropertyName)
                {
                    case nameof(IsLogConfirmationEnabled):
                        await SaveLogConfirmationSetting();
                        break;
                    case nameof(IsPayConfirmationEnabled):
                        await SavePayConfirmationSetting();
                        break;
                    case nameof(IsWorkReminderEnabled):
                        await SaveWorkReminderSetting();
                        break;
                    case nameof(IsBreakReminderEnabled):
                        await SaveBreakReminderSetting();
                        break;
                    case nameof(IsPaymentReminderEnabled):
                        await SavePaymentReminderSetting();
                        break;
                    case nameof(CurrentLanguage):
                        await SaveLanguageSetting();
                        break;
                }
            }
        }

        /// <summary>
        /// 本地化变更事件处理
        /// </summary>
        private void OnLocalizationChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // 更新所有本地化文本
            Title = _localizationService.GetLocalizedString("Settings");
            OnPropertyChanged(nameof(LocalizedTexts));
        }

        #region Observable Properties

        /// <summary>
        /// 用户头像URL
        /// </summary>
        [ObservableProperty]
        private string userAvatarUrl = "https://via.placeholder.com/80";

        /// <summary>
        /// 用户名
        /// </summary>
        [ObservableProperty]
        private string userName = "John Worker";

        /// <summary>
        /// 用户邮箱
        /// </summary>
        [ObservableProperty]
        private string userEmail = "john.worker@email.com";

        /// <summary>
        /// 注册时间
        /// </summary>
        [ObservableProperty]
        private string memberSince = "Member since Jan 2024";

        /// <summary>
        /// Log确认开关状态
        /// </summary>
        [ObservableProperty]
        private bool isLogConfirmationEnabled;

        /// <summary>
        /// Pay确认开关状态
        /// </summary>
        [ObservableProperty]
        private bool isPayConfirmationEnabled;

        /// <summary>
        /// 工作提醒开关状态
        /// </summary>
        [ObservableProperty]
        private bool isWorkReminderEnabled;

        /// <summary>
        /// 休息提醒开关状态
        /// </summary>
        [ObservableProperty]
        private bool isBreakReminderEnabled;

        /// <summary>
        /// 工资确认提醒开关状态
        /// </summary>
        [ObservableProperty]
        private bool isPaymentReminderEnabled;

        /// <summary>
        /// 当前时区
        /// </summary>
        [ObservableProperty]
        private string currentTimeZone = "Sydney";

        /// <summary>
        /// 时间格式（24小时制）
        /// </summary>
        [ObservableProperty]
        private bool is24HourFormat = true;

        /// <summary>
        /// 时间格式显示文本
        /// </summary>
        [ObservableProperty]
        private string timeFormatText = "24 Hour";

        /// <summary>
        /// 当前语言
        /// </summary>
        [ObservableProperty]
        private string currentLanguage = "English";

        /// <summary>
        /// 应用版本
        /// </summary>
        [ObservableProperty]
        private string appVersion = "1.0.0";

        /// <summary>
        /// 当前语言代码
        /// </summary>
        [ObservableProperty]
        private string currentLanguageCode = "en";

        /// <summary>
        /// 本地化文本集合
        /// </summary>
        public LocalizedTexts LocalizedTexts => new(_localizationService);

        #endregion

        #region Commands

        /// <summary>
        /// 编辑个人资料命令
        /// </summary>
        [RelayCommand]
        private async Task EditProfileAsync()
        {
            await ShowSuccessAsync("Profile editing feature coming soon!", "Edit Profile");
        }

        /// <summary>
        /// 保存Log确认设置
        /// </summary>
        private async Task SaveLogConfirmationSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 保存设置到本地存储
                await SecureStorage.SetAsync("LogConfirmationEnabled", IsLogConfirmationEnabled.ToString());

                // 发送消息通知其他页面设置已更改
                WeakReferenceMessenger.Default.Send(new LogConfirmationSettingChangedMessage(IsLogConfirmationEnabled));

                var status = IsLogConfirmationEnabled ? "enabled" : "disabled";
                await ShowSuccessAsync($"Log confirmation {status}", "Settings Updated");
            });
        }

        /// <summary>
        /// 保存Log确认设置（公共方法，供UI调用）
        /// </summary>
        public async Task SaveLogConfirmationSettingAsync(bool isEnabled)
        {
            IsLogConfirmationEnabled = isEnabled;
            await SaveLogConfirmationSetting();
        }

        /// <summary>
        /// 保存Pay确认设置
        /// </summary>
        private async Task SavePayConfirmationSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 保存设置到本地存储
                await SecureStorage.SetAsync("PayConfirmationEnabled", IsPayConfirmationEnabled.ToString());

                var status = IsPayConfirmationEnabled ? "enabled" : "disabled";
                await ShowSuccessAsync($"Pay confirmation {status}", "Settings Updated");
            });
        }

        /// <summary>
        /// 保存工作提醒设置
        /// </summary>
        private async Task SaveWorkReminderSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 保存设置到本地存储
                await SecureStorage.SetAsync("WorkReminderEnabled", IsWorkReminderEnabled.ToString());

                // 配置本地通知
                await ConfigureWorkReminders();

                var status = IsWorkReminderEnabled ? "enabled" : "disabled";
                await ShowSuccessAsync($"Work reminders {status}", "Notification Settings");
            });
        }

        /// <summary>
        /// 保存休息提醒设置
        /// </summary>
        private async Task SaveBreakReminderSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 保存设置到本地存储
                await SecureStorage.SetAsync("BreakReminderEnabled", IsBreakReminderEnabled.ToString());

                // 配置本地通知
                await ConfigureBreakReminders();

                var status = IsBreakReminderEnabled ? "enabled" : "disabled";
                await ShowSuccessAsync($"Break reminders {status}", "Notification Settings");
            });
        }

        /// <summary>
        /// 保存工资确认提醒设置
        /// </summary>
        private async Task SavePaymentReminderSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 保存设置到本地存储
                await SecureStorage.SetAsync("PaymentReminderEnabled", IsPaymentReminderEnabled.ToString());

                // 配置本地通知
                await ConfigurePaymentReminders();

                var status = IsPaymentReminderEnabled ? "enabled" : "disabled";
                await ShowSuccessAsync($"Payment reminders {status}", "Notification Settings");
            });
        }

        /// <summary>
        /// 时区设置命令
        /// </summary>
        [RelayCommand]
        private async Task SelectTimeZoneAsync()
        {
            var timeZones = new[] { "Sydney", "Melbourne", "Brisbane", "Perth", "Adelaide", "Darwin", "Hobart" };
            var result = await Application.Current!.MainPage!.DisplayActionSheet(
                "Select Time Zone", "Cancel", null, timeZones);

            if (!string.IsNullOrEmpty(result) && result != "Cancel")
            {
                CurrentTimeZone = result;
                await SecureStorage.SetAsync("TimeZone", result);
                await ShowSuccessAsync($"Time zone set to {result}", "Settings Updated");
            }
        }

        /// <summary>
        /// 时间格式设置命令
        /// </summary>
        [RelayCommand]
        private async Task ToggleTimeFormatAsync()
        {
            Is24HourFormat = !Is24HourFormat;
            TimeFormatText = Is24HourFormat ? "24 Hour" : "12 Hour";
            
            await SecureStorage.SetAsync("Is24HourFormat", Is24HourFormat.ToString());
            await ShowSuccessAsync($"Time format set to {TimeFormatText}", "Settings Updated");
        }

        /// <summary>
        /// 语言设置命令
        /// </summary>
        [RelayCommand]
        private async Task SelectLanguageAsync()
        {
            var supportedLanguages = _localizationService.GetSupportedLanguages();
            var languageNames = supportedLanguages.Select(l => l.DisplayName).ToArray();

            var result = await Application.Current!.MainPage!.DisplayActionSheet(
                _localizationService.GetLocalizedString("SelectLanguage"),
                _localizationService.GetLocalizedString("Cancel"),
                null,
                languageNames);

            if (!string.IsNullOrEmpty(result) && result != _localizationService.GetLocalizedString("Cancel"))
            {
                var selectedLanguage = supportedLanguages.FirstOrDefault(l => l.DisplayName == result);
                if (selectedLanguage != null)
                {
                    CurrentLanguageCode = selectedLanguage.Code;
                    CurrentLanguage = selectedLanguage.NativeName;

                    // 应用语言变更
                    _localizationService.SetLanguage(selectedLanguage.Code);

                    // 保存到本地存储
                    await SecureStorage.SetAsync("LanguageCode", selectedLanguage.Code);
                    await SecureStorage.SetAsync("Language", selectedLanguage.NativeName);

                    // 显示成功消息
                    var message = $"{_localizationService.GetLocalizedString("Language")} {_localizationService.GetLocalizedString("SettingsUpdated")}";
                    await ShowSuccessAsync(message, _localizationService.GetLocalizedString("SettingsUpdated"));
                }
            }
        }

        /// <summary>
        /// 保存语言设置
        /// </summary>
        private async Task SaveLanguageSetting()
        {
            await SafeExecuteAsync(async () =>
            {
                // 应用语言变更
                _localizationService.SetLanguage(CurrentLanguageCode);

                // 保存到本地存储
                await SecureStorage.SetAsync("LanguageCode", CurrentLanguageCode);
                await SecureStorage.SetAsync("Language", CurrentLanguage);

                // 显示成功消息
                var message = $"{_localizationService.GetLocalizedString("Language")} {_localizationService.GetLocalizedString("SettingsUpdated")}";
                await ShowSuccessAsync(message, _localizationService.GetLocalizedString("SettingsUpdated"));
            });
        }

        /// <summary>
        /// 闹钟设置命令
        /// </summary>
        [RelayCommand]
        private async Task OpenAlarmSettingsAsync()
        {
            try
            {
                // 尝试打开系统闹钟应用
                var uri = DeviceInfo.Platform == DevicePlatform.iOS 
                    ? "clock-alarm://" 
                    : "android.intent.action.SET_ALARM";
                
                await Launcher.OpenAsync(uri);
            }
            catch
            {
                await ShowErrorAsync("Unable to open alarm settings. Please open your phone's alarm app manually.", "System Integration");
            }
        }

        /// <summary>
        /// 日历导出命令
        /// </summary>
        [RelayCommand]
        private async Task ExportToCalendarAsync()
        {
            await ShowSuccessAsync("Calendar export feature coming soon!", "Export to Calendar");
        }

        /// <summary>
        /// 数据导出命令
        /// </summary>
        [RelayCommand]
        private async Task ExportDataAsync()
        {
            await ShowSuccessAsync("Data export feature coming soon!", "Export Data");
        }

        /// <summary>
        /// 备份同步命令
        /// </summary>
        [RelayCommand]
        private async Task BackupSyncAsync()
        {
            await ShowSuccessAsync("Backup & sync feature coming soon!", "Backup & Sync");
        }

        /// <summary>
        /// 关于应用命令
        /// </summary>
        [RelayCommand]
        private async Task AboutAppAsync()
        {
            await ShowSuccessAsync($"Scheduler App\nVersion {AppVersion}\n\nA work schedule management app for busy workers.", "About");
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// 加载用户资料
        /// </summary>
        private void LoadUserProfile()
        {
            // 这里可以从数据库或API加载用户资料
            // 暂时使用模拟数据
            UserName = "John Worker";
            UserEmail = "john.worker@email.com";
            MemberSince = $"Member since {DateTime.Now.AddMonths(-6):MMM yyyy}";
        }

        /// <summary>
        /// 加载设置
        /// </summary>
        private async void LoadSettings()
        {
            try
            {
                // 停止变更跟踪，避免在初始化时触发变更事件
                _changeTracker.StopTracking();

                // 从本地存储加载设置
                var logConfirmation = await SecureStorage.GetAsync("LogConfirmationEnabled");
                IsLogConfirmationEnabled = bool.Parse(logConfirmation ?? "true");

                var payConfirmation = await SecureStorage.GetAsync("PayConfirmationEnabled");
                IsPayConfirmationEnabled = bool.Parse(payConfirmation ?? "true");

                var timeZone = await SecureStorage.GetAsync("TimeZone");
                CurrentTimeZone = timeZone ?? "Sydney";

                var timeFormat = await SecureStorage.GetAsync("Is24HourFormat");
                Is24HourFormat = bool.Parse(timeFormat ?? "true");
                TimeFormatText = Is24HourFormat ? _localizationService.GetLocalizedString("Hour24") : _localizationService.GetLocalizedString("Hour12");

                // 加载语言设置
                var languageCode = await SecureStorage.GetAsync("LanguageCode");
                CurrentLanguageCode = languageCode ?? "en";

                var language = await SecureStorage.GetAsync("Language");
                CurrentLanguage = language ?? _localizationService.GetLocalizedString("English");

                // 应用语言设置
                _localizationService.SetLanguage(CurrentLanguageCode);

                // 加载通知设置
                var workReminder = await SecureStorage.GetAsync("WorkReminderEnabled");
                IsWorkReminderEnabled = bool.Parse(workReminder ?? "true");

                var breakReminder = await SecureStorage.GetAsync("BreakReminderEnabled");
                IsBreakReminderEnabled = bool.Parse(breakReminder ?? "true");

                var paymentReminder = await SecureStorage.GetAsync("PaymentReminderEnabled");
                IsPaymentReminderEnabled = bool.Parse(paymentReminder ?? "true");

                // 获取应用版本
                AppVersion = AppInfo.VersionString;

                // 设置原始值用于变更跟踪
                SetOriginalValues();

                // 开始变更跟踪
                _changeTracker.StartTracking();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"加载设置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 配置工作提醒通知
        /// </summary>
        private async Task ConfigureWorkReminders()
        {
            try
            {
                if (IsWorkReminderEnabled)
                {
                    // 请求通知权限
                    await LocalNotificationCenter.Current.RequestNotificationPermission();

                    // 创建工作提醒通知（示例：每天早上8点提醒）
                    var request = new NotificationRequest
                    {
                        NotificationId = 1001,
                        Title = "Work Reminder",
                        Subtitle = "Scheduler",
                        Description = "Don't forget to check your work schedule for today!",
                        BadgeNumber = 1,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Today.AddHours(8), // 早上8点
                            NotifyRepeatInterval = TimeSpan.FromDays(1) // 每天重复
                        }
                    };

                    await LocalNotificationCenter.Current.Show(request);
                }
                else
                {
                    // 取消工作提醒通知
                    LocalNotificationCenter.Current.Cancel(1001);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置工作提醒失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 配置休息提醒通知
        /// </summary>
        private async Task ConfigureBreakReminders()
        {
            try
            {
                if (IsBreakReminderEnabled)
                {
                    // 请求通知权限
                    await LocalNotificationCenter.Current.RequestNotificationPermission();

                    // 创建休息提醒通知（示例：工作2小时后提醒休息）
                    var request = new NotificationRequest
                    {
                        NotificationId = 1002,
                        Title = "Break Time",
                        Subtitle = "Scheduler",
                        Description = "Time to take a break! You've been working hard.",
                        BadgeNumber = 1,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = DateTime.Now.AddHours(2), // 2小时后
                            NotifyRepeatInterval = TimeSpan.FromHours(2) // 每2小时重复
                        }
                    };

                    await LocalNotificationCenter.Current.Show(request);
                }
                else
                {
                    // 取消休息提醒通知
                    LocalNotificationCenter.Current.Cancel(1002);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置休息提醒失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 配置工资确认提醒通知
        /// </summary>
        private async Task ConfigurePaymentReminders()
        {
            try
            {
                if (IsPaymentReminderEnabled)
                {
                    // 请求通知权限
                    await LocalNotificationCenter.Current.RequestNotificationPermission();

                    // 创建工资确认提醒通知（示例：每月最后一天提醒）
                    var lastDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));

                    var request = new NotificationRequest
                    {
                        NotificationId = 1003,
                        Title = "Payment Confirmation",
                        Subtitle = "Scheduler",
                        Description = "Don't forget to confirm your payment records for this month!",
                        BadgeNumber = 1,
                        Schedule = new NotificationRequestSchedule
                        {
                            NotifyTime = lastDayOfMonth.AddHours(18), // 月末下午6点
                            NotifyRepeatInterval = TimeSpan.FromDays(30) // 每月重复
                        }
                    };

                    await LocalNotificationCenter.Current.Show(request);
                }
                else
                {
                    // 取消工资确认提醒通知
                    LocalNotificationCenter.Current.Cancel(1003);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置工资确认提醒失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 设置原始值用于变更跟踪
        /// </summary>
        private void SetOriginalValues()
        {
            _changeTracker.SetOriginalValue(nameof(IsLogConfirmationEnabled), IsLogConfirmationEnabled);
            _changeTracker.SetOriginalValue(nameof(IsPayConfirmationEnabled), IsPayConfirmationEnabled);
            _changeTracker.SetOriginalValue(nameof(IsWorkReminderEnabled), IsWorkReminderEnabled);
            _changeTracker.SetOriginalValue(nameof(IsBreakReminderEnabled), IsBreakReminderEnabled);
            _changeTracker.SetOriginalValue(nameof(IsPaymentReminderEnabled), IsPaymentReminderEnabled);
            _changeTracker.SetOriginalValue(nameof(CurrentTimeZone), CurrentTimeZone);
            _changeTracker.SetOriginalValue(nameof(Is24HourFormat), Is24HourFormat);
            _changeTracker.SetOriginalValue(nameof(CurrentLanguage), CurrentLanguage);
            _changeTracker.SetOriginalValue(nameof(CurrentLanguageCode), CurrentLanguageCode);
        }

        /// <summary>
        /// 获取属性值
        /// </summary>
        /// <param name="propertyName">属性名</param>
        /// <returns>属性值</returns>
        private object? GetPropertyValue(string? propertyName)
        {
            return propertyName switch
            {
                nameof(IsLogConfirmationEnabled) => IsLogConfirmationEnabled,
                nameof(IsPayConfirmationEnabled) => IsPayConfirmationEnabled,
                nameof(IsWorkReminderEnabled) => IsWorkReminderEnabled,
                nameof(IsBreakReminderEnabled) => IsBreakReminderEnabled,
                nameof(IsPaymentReminderEnabled) => IsPaymentReminderEnabled,
                nameof(CurrentTimeZone) => CurrentTimeZone,
                nameof(Is24HourFormat) => Is24HourFormat,
                nameof(CurrentLanguage) => CurrentLanguage,
                nameof(CurrentLanguageCode) => CurrentLanguageCode,
                _ => null
            };
        }

        #endregion
    }

    /// <summary>
    /// 本地化文本集合
    /// </summary>
    public class LocalizedTexts
    {
        private readonly LocalizationService _localizationService;

        public LocalizedTexts(LocalizationService localizationService)
        {
            _localizationService = localizationService;
        }

        // Settings Page
        public string Settings => _localizationService.GetLocalizedString("Settings");
        public string Edit => _localizationService.GetLocalizedString("Edit");
        public string WorkSettings => _localizationService.GetLocalizedString("WorkSettings");
        public string LogConfirmation => _localizationService.GetLocalizedString("LogConfirmation");
        public string LogConfirmationDesc => _localizationService.GetLocalizedString("LogConfirmationDesc");
        public string PayConfirmation => _localizationService.GetLocalizedString("PayConfirmation");
        public string PayConfirmationDesc => _localizationService.GetLocalizedString("PayConfirmationDesc");
        public string Notifications => _localizationService.GetLocalizedString("Notifications");
        public string WorkReminders => _localizationService.GetLocalizedString("WorkReminders");
        public string WorkRemindersDesc => _localizationService.GetLocalizedString("WorkRemindersDesc");
        public string BreakReminders => _localizationService.GetLocalizedString("BreakReminders");
        public string BreakRemindersDesc => _localizationService.GetLocalizedString("BreakRemindersDesc");
        public string PaymentNotifications => _localizationService.GetLocalizedString("PaymentNotifications");
        public string PaymentNotificationsDesc => _localizationService.GetLocalizedString("PaymentNotificationsDesc");
        public string DisplayTime => _localizationService.GetLocalizedString("DisplayTime");
        public string TimeZone => _localizationService.GetLocalizedString("TimeZone");
        public string TimeFormat => _localizationService.GetLocalizedString("TimeFormat");
        public string Language => _localizationService.GetLocalizedString("Language");
        public string SystemIntegration => _localizationService.GetLocalizedString("SystemIntegration");
        public string AlarmSettings => _localizationService.GetLocalizedString("AlarmSettings");
        public string AlarmSettingsDesc => _localizationService.GetLocalizedString("AlarmSettingsDesc");
        public string ExportToCalendar => _localizationService.GetLocalizedString("ExportToCalendar");
        public string ExportToCalendarDesc => _localizationService.GetLocalizedString("ExportToCalendarDesc");
        public string DataManagement => _localizationService.GetLocalizedString("DataManagement");
        public string ExportData => _localizationService.GetLocalizedString("ExportData");
        public string ExportDataDesc => _localizationService.GetLocalizedString("ExportDataDesc");
        public string BackupSync => _localizationService.GetLocalizedString("BackupSync");
        public string BackupSyncDesc => _localizationService.GetLocalizedString("BackupSyncDesc");
        public string AboutApp => _localizationService.GetLocalizedString("AboutApp");

        // Messages
        public string SettingsUpdated => _localizationService.GetLocalizedString("SettingsUpdated");
        public string NotificationSettings => _localizationService.GetLocalizedString("NotificationSettings");
        public string Enabled => _localizationService.GetLocalizedString("Enabled");
        public string Disabled => _localizationService.GetLocalizedString("Disabled");
    }
}
