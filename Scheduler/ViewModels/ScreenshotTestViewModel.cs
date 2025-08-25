// 引入必要的命名空间 / Import necessary namespaces
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Scheduler.Services;
using System.Diagnostics;

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 截图功能测试视图模型 / Screenshot Feature Test ViewModel
    /// </summary>
    public partial class ScreenshotTestViewModel : BaseViewModel
    {
        private readonly IScreenshotService _screenshotService;
        private readonly ScreenshotTestService _screenshotTestService;

        /// <summary>
        /// 构造函数 / Constructor
        /// </summary>
        /// <param name="screenshotService">截图服务 / Screenshot service</param>
        /// <param name="screenshotTestService">截图测试服务 / Screenshot test service</param>
        public ScreenshotTestViewModel(IScreenshotService screenshotService, ScreenshotTestService screenshotTestService)
        {
            _screenshotService = screenshotService;
            _screenshotTestService = screenshotTestService;
            Title = "截图功能测试";
            TestResult = string.Empty;
        }

        #region Properties

        [ObservableProperty]
        private string testResult = string.Empty;

        /// <summary>
        /// 是否有测试结果 / Whether there are test results
        /// </summary>
        public bool HasTestResult => !string.IsNullOrEmpty(TestResult);

        /// <summary>
        /// 是否没有测试结果 / Whether there are no test results
        /// </summary>
        public bool HasNoTestResult => string.IsNullOrEmpty(TestResult);

        #endregion

        #region Commands

        /// <summary>
        /// 检查服务状态命令 / Check service status command
        /// </summary>
        [RelayCommand]
        private async Task CheckServiceStatusAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                Debug.WriteLine("开始检查截图服务状态...");
                
                var status = await _screenshotTestService.GetScreenshotServiceStatusAsync();
                TestResult = $"服务状态检查结果:\n{status}";
                
                OnPropertyChanged(nameof(HasTestResult));
                OnPropertyChanged(nameof(HasNoTestResult));
                
                Debug.WriteLine($"服务状态: {status}");
            });
        }

        /// <summary>
        /// 测试截图命令 / Test screenshot command
        /// </summary>
        [RelayCommand]
        private async Task TestScreenshotAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                Debug.WriteLine("开始测试截图功能...");
                
                try
                {
                    var fileName = $"test_screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    var filePath = await _screenshotService.CaptureScreenAsync(fileName);
                    
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        TestResult = $"截图测试成功!\n\n文件路径: {filePath}\n文件名: {Path.GetFileName(filePath)}\n时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                        await ShowSuccessAsync("截图测试成功!", "测试结果");
                    }
                    else
                    {
                        TestResult = $"截图测试失败!\n\n错误: 无法保存截图文件\n时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                        await ShowErrorAsync("截图测试失败，无法保存文件", "测试结果");
                    }
                }
                catch (Exception ex)
                {
                    TestResult = $"截图测试异常!\n\n错误信息: {ex.Message}\n时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                    await ShowErrorAsync($"截图测试异常: {ex.Message}", "测试结果");
                    Debug.WriteLine($"截图测试异常: {ex}");
                }
                
                OnPropertyChanged(nameof(HasTestResult));
                OnPropertyChanged(nameof(HasNoTestResult));
            });
        }

        /// <summary>
        /// 查看截图文件命令 / View screenshot files command
        /// </summary>
        [RelayCommand]
        private async Task ViewScreenshotFilesAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                Debug.WriteLine("开始查看截图文件列表...");
                
                try
                {
                    var screenshotDir = _screenshotService.GetScreenshotDirectory();
                    var files = Directory.GetFiles(screenshotDir, "*.png");
                    
                    if (files.Length > 0)
                    {
                        var fileList = string.Join("\n", files.Select(f => $"- {Path.GetFileName(f)}"));
                        TestResult = $"截图文件列表 (共{files.Length}个文件):\n\n{fileList}\n\n目录: {screenshotDir}";
                    }
                    else
                    {
                        TestResult = $"截图文件列表:\n\n暂无截图文件\n\n目录: {screenshotDir}";
                    }
                }
                catch (Exception ex)
                {
                    TestResult = $"查看文件列表失败!\n\n错误信息: {ex.Message}\n时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                    Debug.WriteLine($"查看截图文件异常: {ex}");
                }
                
                OnPropertyChanged(nameof(HasTestResult));
                OnPropertyChanged(nameof(HasNoTestResult));
            });
        }

        /// <summary>
        /// 返回日历页面命令 / Back to calendar command
        /// </summary>
        [RelayCommand]
        private async Task BackToCalendarAsync()
        {
            await SafeExecuteAsync(async () =>
            {
                await Shell.Current.GoToAsync("//Calendar");
            });
        }

        #endregion

        /// <summary>
        /// 属性更改时触发 / Triggered when property changes
        /// </summary>
        /// <param name="value">新的属性值 / New property value</param>
        partial void OnTestResultChanged(string value)
        {
            OnPropertyChanged(nameof(HasTestResult));
            OnPropertyChanged(nameof(HasNoTestResult));
        }
    }
}
