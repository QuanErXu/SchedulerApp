using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Scheduler.Models;
using Scheduler.Services;
using System.Collections.ObjectModel;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 所有雇主列表ViewModel
    /// </summary>
    public partial class AllEmployerViewModel : BaseViewModel, IRecipient<EmployerUpdatedMessage>, IRecipient<LanguageChangedMessage>
    {
        private readonly DatabaseService _databaseService;
        private readonly LocalizationService _localizationService;

        [ObservableProperty]
        private ObservableCollection<Employer> employers = new();

        [ObservableProperty]
        private Employer? selectedEmployer;

        [ObservableProperty]
        private bool hasEmployers;

        [ObservableProperty]
        private bool canEdit;

        [ObservableProperty]
        private bool canDelete;

        [ObservableProperty]
        private string searchText = string.Empty;

        private List<Employer> _allEmployers = new();

        public AllEmployerViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            _localizationService = LocalizationService.Instance;

            // 注册消息接收
            WeakReferenceMessenger.Default.Register<EmployerUpdatedMessage>(this);
            WeakReferenceMessenger.Default.Register<LanguageChangedMessage>(this);
        }

        /// <summary>
        /// 页面出现时初始化
        /// </summary>
        public async Task InitializeAsync()
        {
            await LoadEmployersAsync();
        }

        /// <summary>
        /// 加载雇主列表
        /// </summary>
        [RelayCommand]
        private async Task LoadEmployersAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                _allEmployers = await _databaseService.GetEmployersAsync();
                FilterEmployers();
                
                HasEmployers = Employers.Any();
                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(_localizationService.GetLocalizedString("LoadFailed"), ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 筛选雇主列表
        /// </summary>
        private void FilterEmployers()
        {
            var filteredEmployers = _allEmployers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var searchTerm = SearchText.Trim().ToLower();
                filteredEmployers = filteredEmployers.Where(e => 
                    e.Name.ToLower().Contains(searchTerm) ||
                    (e.ContactInfo?.ToLower().Contains(searchTerm) ?? false) ||
                    (e.WorkLocation?.ToLower().Contains(searchTerm) ?? false));
            }

            Employers.Clear();
            foreach (var employer in filteredEmployers.OrderBy(e => e.Name))
            {
                Employers.Add(employer);
            }
        }

        /// <summary>
        /// 搜索文本变化时触发
        /// </summary>
        partial void OnSearchTextChanged(string value)
        {
            FilterEmployers();
            HasEmployers = Employers.Any();
        }

        /// <summary>
        /// 选中雇主变化时触发
        /// </summary>
        partial void OnSelectedEmployerChanged(Employer? value)
        {
            UpdateButtonStates();
        }

        /// <summary>
        /// 更新按钮状态
        /// </summary>
        private void UpdateButtonStates()
        {
            CanEdit = SelectedEmployer != null;
            CanDelete = SelectedEmployer != null;
        }

        /// <summary>
        /// 新增雇主
        /// </summary>
        [RelayCommand]
        private async Task AddEmployerAsync()
        {
            await Shell.Current.GoToAsync("EmployerView");
        }

        /// <summary>
        /// 编辑选中的雇主
        /// </summary>
        [RelayCommand]
        private async Task EditEmployerAsync()
        {
            if (SelectedEmployer == null) return;

            await Shell.Current.GoToAsync($"EmployerView?employerId={SelectedEmployer.Id}");
        }

        /// <summary>
        /// 删除选中的雇主
        /// </summary>
        [RelayCommand]
        private async Task DeleteEmployerAsync()
        {
            if (SelectedEmployer == null) return;

            try
            {
                // 确认删除
                var confirmTitle = _localizationService.GetLocalizedString("ConfirmDelete");
                var confirmMessage = _localizationService.GetString("ConfirmDeleteEmployer", SelectedEmployer.Name);
                var deleteText = _localizationService.GetLocalizedString("Delete");
                var cancelText = _localizationService.GetLocalizedString("Cancel");

                bool confirmed = await Application.Current!.MainPage!.DisplayAlert(
                    confirmTitle,
                    confirmMessage,
                    deleteText,
                    cancelText);

                if (!confirmed) return;

                IsBusy = true;

                await _databaseService.DeleteEmployerAsync(SelectedEmployer);

                // 发送雇主更新消息
                WeakReferenceMessenger.Default.Send(new EmployerUpdatedMessage());

                var successTitle = _localizationService.GetLocalizedString("DeleteSuccess");
                var successMessage = _localizationService.GetString("EmployerDeleted", SelectedEmployer.Name);
                await ShowSuccessAsync(successTitle, successMessage);

                // 重新加载列表
                await LoadEmployersAsync();

                // 清除选择
                SelectedEmployer = null;
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(_localizationService.GetLocalizedString("DeleteFailed"), ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// 返回Home页面
        /// </summary>
        [RelayCommand]
        private async Task GoToHomeAsync()
        {
            await Shell.Current.GoToAsync("//Main/Home");
        }

        /// <summary>
        /// 刷新列表
        /// </summary>
        [RelayCommand]
        private async Task RefreshAsync()
        {
            await LoadEmployersAsync();
        }

        /// <summary>
        /// 接收雇主更新消息
        /// </summary>
        public void Receive(EmployerUpdatedMessage message)
        {
            // 在UI线程上重新加载数据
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
            // 语言更改时，UI文本会通过绑定自动更新
            // 这里可以处理需要重新计算的本地化内容
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        public void Cleanup()
        {
            WeakReferenceMessenger.Default.Unregister<EmployerUpdatedMessage>(this);
            WeakReferenceMessenger.Default.Unregister<LanguageChangedMessage>(this);
        }
    }
}
