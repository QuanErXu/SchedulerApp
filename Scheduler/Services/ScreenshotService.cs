// 引入必要的命名空间 / Import necessary namespaces
using Microsoft.Maui.Media;
using System.IO;

namespace Scheduler.Services
{
    /// <summary>
    /// 截图服务接口 / Screenshot Service Interface
    /// 定义截图功能的基本操作
    /// Defines basic operations for screenshot functionality
    /// </summary>
    public interface IScreenshotService
    {
        /// <summary>
        /// 截取当前屏幕并保存到本地 / Capture current screen and save to local
        /// </summary>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>保存的文件路径 / Saved file path</returns>
        Task<string?> CaptureScreenAsync(string? fileName = null);

        /// <summary>
        /// 截取指定视图并保存到本地 / Capture specific view and save to local
        /// </summary>
        /// <param name="view">要截图的视图 / View to capture</param>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>保存的文件路径 / Saved file path</returns>
        Task<string?> CaptureViewAsync(VisualElement view, string? fileName = null);

        /// <summary>
        /// 截取屏幕并显示预览悬浮框 / Capture screen and show preview modal
        /// </summary>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>截图结果 / Screenshot result</returns>
        Task<ViewModels.ScreenshotResult> CaptureWithPreviewAsync(string? fileName = null);

        /// <summary>
        /// 获取截图保存目录 / Get screenshot save directory
        /// </summary>
        /// <returns>截图目录路径 / Screenshot directory path</returns>
        string GetScreenshotDirectory();

        /// <summary>
        /// 获取设备相册路径 / Get device gallery path
        /// </summary>
        /// <returns>相册路径 / Gallery path</returns>
        string GetGalleryDirectory();

        /// <summary>
        /// 获取下载文件夹路径 / Get downloads folder path
        /// </summary>
        /// <returns>下载文件夹路径 / Downloads folder path</returns>
        string GetDownloadsDirectory();

        /// <summary>
        /// 保存文件到指定位置 / Save file to specified location
        /// </summary>
        /// <param name="sourcePath">源文件路径 / Source file path</param>
        /// <param name="targetPath">目标文件路径 / Target file path</param>
        /// <returns>是否成功 / Success status</returns>
        Task<bool> SaveFileToLocationAsync(string sourcePath, string targetPath);
    }

    /// <summary>
    /// 截图服务实现 / Screenshot Service Implementation
    /// 负责处理应用程序的截图功能
    /// Responsible for handling application screenshot functionality
    /// </summary>
    public class ScreenshotService : IScreenshotService
    {
        private readonly string _screenshotDirectory;

        /// <summary>
        /// 构造函数 / Constructor
        /// 初始化截图服务并创建保存目录
        /// Initialize screenshot service and create save directory
        /// </summary>
        public ScreenshotService()
        {
            // 创建截图保存目录 / Create screenshot save directory
            _screenshotDirectory = Path.Combine(FileSystem.AppDataDirectory, "Screenshots");
            
            try
            {
                if (!Directory.Exists(_screenshotDirectory))
                {
                    Directory.CreateDirectory(_screenshotDirectory);
                    System.Diagnostics.Debug.WriteLine($"截图目录已创建: {_screenshotDirectory}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"创建截图目录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 截取当前屏幕并保存到本地 / Capture current screen and save to local
        /// </summary>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>保存的文件路径 / Saved file path</returns>
        public async Task<string?> CaptureScreenAsync(string? fileName = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("开始截取屏幕...");

                // 生成文件名 / Generate file name
                if (string.IsNullOrEmpty(fileName))
                {
                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    fileName = $"schedule_screenshot_{timestamp}.png";
                }

                // 确保文件名有正确的扩展名 / Ensure file name has correct extension
                if (!fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    fileName += ".png";
                }

                var filePath = Path.Combine(_screenshotDirectory, fileName);

                // 使用Microsoft.Maui.Media进行截图 / Use Microsoft.Maui.Media for capturing
                var screenshotResult = await Screenshot.Default.CaptureAsync();

                if (screenshotResult != null)
                {
                    // 保存截图到文件 / Save screenshot to file
                    using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        await screenshotResult.CopyToAsync(fileStream);
                    }

                    System.Diagnostics.Debug.WriteLine($"截图已保存到: {filePath}");
                    return filePath;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("截图失败: 无法获取屏幕图像");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"截图失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 截取指定视图并保存到本地 / Capture specific view and save to local
        /// </summary>
        /// <param name="view">要截图的视图 / View to capture</param>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>保存的文件路径 / Saved file path</returns>
        public async Task<string?> CaptureViewAsync(VisualElement view, string? fileName = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"开始截取视图: {view.GetType().Name}");

                // 生成文件名 / Generate file name
                if (string.IsNullOrEmpty(fileName))
                {
                    var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    fileName = $"calendar_view_{timestamp}.png";
                }

                // 确保文件名有正确的扩展名 / Ensure file name has correct extension
                if (!fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    fileName += ".png";
                }

                var filePath = Path.Combine(_screenshotDirectory, fileName);

                // 对于特定视图的截图，我们使用屏幕截图作为备选方案
                // For specific view screenshots, we use screen capture as fallback
                var screenshotResult = await Screenshot.Default.CaptureAsync();

                if (screenshotResult != null)
                {
                    // 保存截图到文件 / Save screenshot to file
                    using (var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                    {
                        await screenshotResult.CopyToAsync(fileStream);
                    }

                    System.Diagnostics.Debug.WriteLine($"视图截图已保存到: {filePath}");
                    return filePath;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("视图截图失败: 无法获取图像");
                    return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"视图截图失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 截取屏幕并显示预览悬浮框 / Capture screen and show preview modal
        /// </summary>
        /// <param name="fileName">文件名（可选）/ File name (optional)</param>
        /// <returns>截图结果 / Screenshot result</returns>
        public async Task<ViewModels.ScreenshotResult> CaptureWithPreviewAsync(string? fileName = null)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("开始截取屏幕并显示预览...");

                // 首先截取屏幕到临时文件 / First capture screen to temporary file
                var tempFileName = $"temp_screenshot_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                var tempFilePath = await CaptureScreenAsync(tempFileName);

                if (string.IsNullOrEmpty(tempFilePath))
                {
                    return new ViewModels.ScreenshotResult
                    {
                        Success = false,
                        Message = "Failed to capture screenshot"
                    };
                }

                // 创建任务完成源 / Create task completion source
                var taskCompletionSource = new TaskCompletionSource<ViewModels.ScreenshotResult>();

                // 创建并显示预览页面 / Create and show preview page
                var screenshotService = this; // 传递当前服务实例
                var viewModel = new ViewModels.ScreenshotPreviewViewModel(screenshotService, taskCompletionSource);
                var previewView = new Views.ScreenshotPreviewView(viewModel);

                // 设置截图数据 / Set screenshot data
                await viewModel.SetScreenshotDataAsync(tempFilePath);

                // 显示预览页面 / Show preview page
                await Shell.Current.Navigation.PushModalAsync(previewView);

                // 等待用户操作完成 / Wait for user operation to complete
                var result = await taskCompletionSource.Task;

                // 关闭预览页面 / Close preview page
                await Shell.Current.Navigation.PopModalAsync();

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"截图预览失败: {ex.Message}");
                return new ViewModels.ScreenshotResult
                {
                    Success = false,
                    Message = $"Screenshot preview failed: {ex.Message}"
                };
            }
        }

        /// <summary>
        /// 获取截图保存目录 / Get screenshot save directory
        /// </summary>
        /// <returns>截图目录路径 / Screenshot directory path</returns>
        public string GetScreenshotDirectory()
        {
            return _screenshotDirectory;
        }

        /// <summary>
        /// 获取设备相册路径 / Get device gallery path
        /// </summary>
        /// <returns>相册路径 / Gallery path</returns>
        public string GetGalleryDirectory()
        {
            // Android平台的相册路径 / Android platform gallery path
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Screenshots");
        }

        /// <summary>
        /// 获取下载文件夹路径 / Get downloads folder path
        /// </summary>
        /// <returns>下载文件夹路径 / Downloads folder path</returns>
        public string GetDownloadsDirectory()
        {
            // Android平台的下载文件夹路径 / Android platform downloads folder path
            return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }

        /// <summary>
        /// 保存文件到指定位置 / Save file to specified location
        /// </summary>
        /// <param name="sourcePath">源文件路径 / Source file path</param>
        /// <param name="targetPath">目标文件路径 / Target file path</param>
        /// <returns>是否成功 / Success status</returns>
        public async Task<bool> SaveFileToLocationAsync(string sourcePath, string targetPath)
        {
            try
            {
                if (!File.Exists(sourcePath))
                {
                    System.Diagnostics.Debug.WriteLine($"源文件不存在: {sourcePath}");
                    return false;
                }

                // 确保目标目录存在 / Ensure target directory exists
                var targetDirectory = Path.GetDirectoryName(targetPath);
                if (!string.IsNullOrEmpty(targetDirectory) && !Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }

                // 复制文件 / Copy file
                File.Copy(sourcePath, targetPath, true);

                System.Diagnostics.Debug.WriteLine($"文件保存成功: {sourcePath} -> {targetPath}");
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存文件失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 清理旧的截图文件 / Clean up old screenshot files
        /// </summary>
        /// <param name="daysToKeep">保留天数 / Days to keep</param>
        /// <returns>清理的文件数量 / Number of files cleaned</returns>
        public async Task<int> CleanupOldScreenshotsAsync(int daysToKeep = 30)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-daysToKeep);
                var files = Directory.GetFiles(_screenshotDirectory, "*.png");
                var deletedCount = 0;

                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(file);
                        deletedCount++;
                    }
                }

                System.Diagnostics.Debug.WriteLine($"清理了 {deletedCount} 个旧截图文件");
                return deletedCount;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"清理截图文件失败: {ex.Message}");
                return 0;
            }
        }

        /// <summary>
        /// 获取所有截图文件信息 / Get all screenshot file information
        /// </summary>
        /// <returns>截图文件信息列表 / List of screenshot file information</returns>
        public async Task<List<FileInfo>> GetScreenshotFilesAsync()
        {
            try
            {
                var files = Directory.GetFiles(_screenshotDirectory, "*.png");
                return files.Select(f => new FileInfo(f))
                           .OrderByDescending(f => f.CreationTime)
                           .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取截图文件列表失败: {ex.Message}");
                return new List<FileInfo>();
            }
        }
    }

    // ScreenshotResult类已移动到ViewModels命名空间中
    // ScreenshotResult class has been moved to ViewModels namespace
}
