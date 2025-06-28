using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Scheduler.Models;
using Scheduler.Services;
using System.Collections.ObjectModel;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 雇主信息编辑ViewModel
    /// </summary>
    public partial class EmployerViewModel : BaseViewModel, IRecipient<LanguageChangedMessage>
    {
        private readonly DatabaseService _databaseService;
        private readonly LocalizationService _localizationService;

        [ObservableProperty]
        private int employerId;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string contactInfo = string.Empty;

        [ObservableProperty]
        private decimal hourlyRate;

        [ObservableProperty]
        private decimal overtimeMultiplier = 1.5m;

        [ObservableProperty]
        private int paymentCycleDays = 30;

        [ObservableProperty]
        private string color = "#007ACC";

        [ObservableProperty]
        private string workLocation = string.Empty;

        [ObservableProperty]
        private string notes = string.Empty;

        [ObservableProperty]
        private bool isActive = true;

        [ObservableProperty]
        private bool isEditMode;

        [ObservableProperty]
        private string pageTitle = string.Empty;

        [ObservableProperty]
        private string saveButtonText = string.Empty;

        // 本地化文本属性
        public string FillEmployerInfoText => _localizationService.GetLocalizedString("FillEmployerInfo");
        public string BasicInfoText => _localizationService.GetLocalizedString("BasicInfo");
        public string EmployerNameRequiredText => _localizationService.GetLocalizedString("EmployerNameRequired");
        public string EnterEmployerNameText => _localizationService.GetLocalizedString("EnterEmployerName");
        public string ContactInfoText => _localizationService.GetLocalizedString("ContactInfo");
        public string EnterContactInfoText => _localizationService.GetLocalizedString("EnterContactInfo");
        public string WorkLocationText => _localizationService.GetLocalizedString("WorkLocation");
        public string EnterWorkLocationText => _localizationService.GetLocalizedString("EnterWorkLocation");
        public string SalaryInfoText => _localizationService.GetLocalizedString("SalaryInfo");
        public string HourlyRateRequiredText => _localizationService.GetLocalizedString("HourlyRateRequired");

        // 预定义颜色选项
        public ObservableCollection<string> ColorOptions { get; } = new()
        {
            "#007ACC", "#28A745", "#DC3545", "#FFC107", "#6F42C1",
            "#FD7E14", "#20C997", "#E83E8C", "#6C757D", "#17A2B8"
        };

        public EmployerViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _localizationService = LocalizationService.Instance;

            // 注册语言更改消息
            WeakReferenceMessenger.Default.Register(this);

            // 初始化本地化文本
            UpdateLocalizedTexts();
        }

        /// <summary>
        /// 初始化编辑模式
        /// </summary>
        public async Task InitializeAsync(int? employerId = null)
        {
            try
            {
                IsBusy = true;

                if (employerId.HasValue && employerId.Value > 0)
                {
                    // 编辑模式
                    IsEditMode = true;
                    PageTitle = _localizationService.GetLocalizedString("EditEmployer");
                    SaveButtonText = _localizationService.GetLocalizedString("Update");

                    var employer = await _databaseService.GetEmployerAsync(employerId.Value);
                    if (employer != null)
                    {
                        LoadEmployerData(employer);
                    }
                }
                else
                {
                    // 新增模式
                    IsEditMode = false;
                    PageTitle = _localizationService.GetLocalizedString("AddEmployer");
                    SaveButtonText = _localizationService.GetLocalizedString("Save");
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                await ShowErrorAsync("初始化失败", ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 加载雇主数据到表单
        /// </summary>
        private void LoadEmployerData(Employer employer)
        {
            EmployerId = employer.Id;
            Name = employer.Name;
            ContactInfo = employer.ContactInfo ?? string.Empty;
            HourlyRate = employer.HourlyRate;
            OvertimeMultiplier = employer.OvertimeMultiplier;
            PaymentCycleDays = employer.PaymentCycleDays;
            Color = employer.Color;
            WorkLocation = employer.WorkLocation ?? string.Empty;
            Notes = employer.Notes ?? string.Empty;
            IsActive = employer.IsActive;
        }

        /// <summary>
        /// 重置表单
        /// </summary>
        private void ResetForm()
        {
            EmployerId = 0;
            Name = string.Empty;
            ContactInfo = string.Empty;
            HourlyRate = 0;
            OvertimeMultiplier = 1.5m;
            PaymentCycleDays = 30;
            Color = "#007ACC";
            WorkLocation = string.Empty;
            Notes = string.Empty;
            IsActive = true;
        }

        /// <summary>
        /// 保存雇主信息
        /// </summary>
        [RelayCommand]
        private async Task SaveAsync()
        {
            if (IsBusy) return;

            try
            {
                // 验证输入
                if (!ValidateInput())
                    return;

                IsBusy = true;

                var employer = new Employer
                {
                    Id = EmployerId,
                    Name = Name.Trim(),
                    ContactInfo = string.IsNullOrWhiteSpace(ContactInfo) ? null : ContactInfo.Trim(),
                    HourlyRate = HourlyRate,
                    OvertimeMultiplier = OvertimeMultiplier,
                    PaymentCycleDays = PaymentCycleDays,
                    Color = Color,
                    WorkLocation = string.IsNullOrWhiteSpace(WorkLocation) ? null : WorkLocation.Trim(),
                    Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
                    IsActive = IsActive
                };

                await _databaseService.SaveEmployerAsync(employer);

                // 发送雇主更新消息
                WeakReferenceMessenger.Default.Send(new EmployerUpdatedMessage());

                var successTitle = _localizationService.GetLocalizedString("SaveSuccess");
                var successMessage = IsEditMode
                    ? _localizationService.GetLocalizedString("EmployerInfoUpdated")
                    : _localizationService.GetLocalizedString("NewEmployerAdded");
                await ShowSuccessAsync(successTitle, successMessage);

                // 返回上一页
                await GoBackAsync();
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(_localizationService.GetLocalizedString("SaveFailed"), ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 验证输入数据
        /// </summary>
        private bool ValidateInput()
        {
            var validationFailedTitle = _localizationService.GetLocalizedString("ValidationFailed");

            if (string.IsNullOrWhiteSpace(Name))
            {
                ShowErrorAsync(validationFailedTitle, _localizationService.GetLocalizedString("PleaseEnterEmployerName")).ConfigureAwait(false);
                return false;
            }

            if (HourlyRate <= 0)
            {
                ShowErrorAsync(validationFailedTitle, _localizationService.GetLocalizedString("PleaseEnterValidHourlyRate")).ConfigureAwait(false);
                return false;
            }

            if (OvertimeMultiplier <= 0)
            {
                ShowErrorAsync(validationFailedTitle, _localizationService.GetLocalizedString("PleaseEnterValidOvertimeMultiplier")).ConfigureAwait(false);
                return false;
            }

            if (PaymentCycleDays <= 0)
            {
                ShowErrorAsync(validationFailedTitle, _localizationService.GetLocalizedString("PleaseEnterValidPaymentCycle")).ConfigureAwait(false);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 取消编辑
        /// </summary>
        [RelayCommand]
        private async Task CancelAsync()
        {
            await GoBackAsync();
        }

        /// <summary>
        /// 选择颜色
        /// </summary>
        [RelayCommand]
        private void SelectColor(string selectedColor)
        {
            Color = selectedColor;
        }

        /// <summary>
        /// 查看所有雇主
        /// </summary>
        [RelayCommand]
        private async Task ViewAllEmployersAsync()
        {
            await Shell.Current.GoToAsync("AllEmployer");
        }

        /// <summary>
        /// 返回上一页
        /// </summary>
        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }

        /// <summary>
        /// 更新本地化文本
        /// </summary>
        private void UpdateLocalizedTexts()
        {
            if (IsEditMode)
            {
                PageTitle = _localizationService.GetLocalizedString("EditEmployer");
                SaveButtonText = _localizationService.GetLocalizedString("Update");
            }
            else
            {
                PageTitle = _localizationService.GetLocalizedString("AddEmployer");
                SaveButtonText = _localizationService.GetLocalizedString("Save");
            }

            // 通知所有本地化文本属性更改
            OnPropertyChanged(nameof(FillEmployerInfoText));
            OnPropertyChanged(nameof(BasicInfoText));
            OnPropertyChanged(nameof(EmployerNameRequiredText));
            OnPropertyChanged(nameof(EnterEmployerNameText));
            OnPropertyChanged(nameof(ContactInfoText));
            OnPropertyChanged(nameof(EnterContactInfoText));
            OnPropertyChanged(nameof(WorkLocationText));
            OnPropertyChanged(nameof(EnterWorkLocationText));
            OnPropertyChanged(nameof(SalaryInfoText));
            OnPropertyChanged(nameof(HourlyRateRequiredText));
        }

        /// <summary>
        /// 接收语言更改消息
        /// </summary>
        public void Receive(LanguageChangedMessage message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                UpdateLocalizedTexts();
            });
        }
    }

    /// <summary>
    /// 雇主更新消息
    /// </summary>
    public class EmployerUpdatedMessage
    {
    }
}
