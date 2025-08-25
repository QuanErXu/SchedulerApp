// 引入必要的命名空间 / Import necessary namespaces
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Scheduler.Services;

#if ANDROID
using AndroidX.Core.Content;
#endif

namespace Scheduler.ViewModels
{
    /// <summary>
    /// 截图预览悬浮框视图模型 / Screenshot Preview Modal View Model
    /// 处理截图预览、存储位置选择和用户交互
    /// Handles screenshot preview, storage location selection and user interaction
    /// </summary>
    public partial class ScreenshotPreviewViewModel : BaseViewModel
    {
        private readonly IScreenshotService _screenshotService;
        private readonly TaskCompletionSource<ScreenshotResult> _taskCompletionSource;

        // 截图文件路径 / Screenshot file path
        [ObservableProperty]
        private string screenshotPath = string.Empty;

        // 图片源 / Image source
        [ObservableProperty]
        private ImageSource? imageSource;

        // 文件名 / File name
        [ObservableProperty]
        private string fileName = string.Empty;

        // 选中的存储位置 / Selected storage location
        [ObservableProperty]
        private StorageLocation selectedStorageLocation = new StorageLocation();

        // 存储位置选项 / Storage location options
        [ObservableProperty]
        private ObservableCollection<StorageLocation> storageLocations = new();

        // 是否显示重命名输入框 / Show rename input
        [ObservableProperty]
        private bool showRenameInput = false;

        // 自定义文件名 / Custom file name
        [ObservableProperty]
        private string customFileName = string.Empty;

        // 保存状态 / Save status
        [ObservableProperty]
        private bool isSaving = false;

        /// <summary>
        /// 构造函数 / Constructor
        /// </summary>
        /// <param name="screenshotService">截图服务 / Screenshot service</param>
        /// <param name="taskCompletionSource">任务完成源 / Task completion source</param>
        public ScreenshotPreviewViewModel(IScreenshotService screenshotService, TaskCompletionSource<ScreenshotResult> taskCompletionSource)
        {
            _screenshotService = screenshotService;
            _taskCompletionSource = taskCompletionSource;
            
            Title = "Screenshot Preview";
            InitializeStorageLocations();
        }

        /// <summary>
        /// 初始化存储位置选项 / Initialize storage location options
        /// </summary>
        private void InitializeStorageLocations()
        {
            StorageLocations.Clear();
            
            // 添加存储位置选项 / Add storage location options
            StorageLocations.Add(new StorageLocation
            {
                Id = "gallery",
                Name = "Device Gallery",
                Description = "Save to device photo gallery",
                Icon = "📷",
                IsAvailable = true
            });

            StorageLocations.Add(new StorageLocation
            {
                Id = "app_internal",
                Name = "App Storage",
                Description = "Save to app internal storage",
                Icon = "📁",
                IsAvailable = true
            });

            StorageLocations.Add(new StorageLocation
            {
                Id = "downloads",
                Name = "Downloads Folder",
                Description = "Save to device downloads folder",
                Icon = "⬇️",
                IsAvailable = true
            });

            StorageLocations.Add(new StorageLocation
            {
                Id = "custom",
                Name = "Custom Location",
                Description = "Choose custom save location",
                Icon = "🗂️",
                IsAvailable = true
            });

            // 默认选择应用存储 / Default to app storage
            SelectedStorageLocation = StorageLocations.First(x => x.Id == "app_internal");
        }

        /// <summary>
        /// 设置截图数据 / Set screenshot data
        /// </summary>
        /// <param name="filePath">文件路径 / File path</param>
        public async Task SetScreenshotDataAsync(string filePath)
        {
            try
            {
                ScreenshotPath = filePath;
                FileName = Path.GetFileNameWithoutExtension(filePath);
                CustomFileName = FileName;

                // 加载图片源 / Load image source
                if (File.Exists(filePath))
                {
                    ImageSource = ImageSource.FromFile(filePath);
                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 图片加载成功 - {filePath}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 文件不存在 - {filePath}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 设置截图数据失败 - {ex.Message}");
                await ShowErrorAsync($"Failed to load screenshot: {ex.Message}");
            }
        }

        /// <summary>
        /// 保存截图命令 / Save screenshot command
        /// </summary>
        [RelayCommand]
        private async Task SaveScreenshotAsync()
        {
            if (IsSaving) return;

            try
            {
                IsSaving = true;
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 开始保存截图到 {SelectedStorageLocation.Name}");

                var finalFileName = ShowRenameInput && !string.IsNullOrWhiteSpace(CustomFileName) 
                    ? CustomFileName 
                    : FileName;

                // 确保文件名有正确的扩展名 / Ensure file name has correct extension
                if (!finalFileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                {
                    finalFileName += ".png";
                }

                var savedPath = await SaveToSelectedLocationAsync(finalFileName);

                if (!string.IsNullOrEmpty(savedPath))
                {
                    var result = new ScreenshotResult
                    {
                        Success = true,
                        FilePath = savedPath,
                        StorageLocation = SelectedStorageLocation.Name,
                        Message = $"Screenshot saved successfully to {SelectedStorageLocation.Name}"
                    };

                    _taskCompletionSource.SetResult(result);
                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 截图保存成功 - {savedPath}");
                }
                else
                {
                    await ShowErrorAsync("Failed to save screenshot. Please try again.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 保存截图失败 - {ex.Message}");
                await ShowErrorAsync($"Failed to save screenshot: {ex.Message}");
            }
            finally
            {
                IsSaving = false;
            }
        }

        /// <summary>
        /// 取消操作命令 / Cancel operation command
        /// </summary>
        [RelayCommand]
        private async Task CancelAsync()
        {
            try
            {
                // 删除临时文件 / Delete temporary file
                if (File.Exists(ScreenshotPath))
                {
                    File.Delete(ScreenshotPath);
                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 临时文件已删除 - {ScreenshotPath}");
                }

                var result = new ScreenshotResult
                {
                    Success = false,
                    Message = "Screenshot cancelled by user"
                };

                _taskCompletionSource.SetResult(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 取消操作失败 - {ex.Message}");
                _taskCompletionSource.SetException(ex);
            }
        }

        /// <summary>
        /// 重新截图命令 / Retake screenshot command
        /// </summary>
        [RelayCommand]
        private async Task RetakeScreenshotAsync()
        {
            try
            {
                // 删除当前截图文件 / Delete current screenshot file
                if (File.Exists(ScreenshotPath))
                {
                    File.Delete(ScreenshotPath);
                }

                var result = new ScreenshotResult
                {
                    Success = false,
                    ShouldRetake = true,
                    Message = "User requested to retake screenshot"
                };

                _taskCompletionSource.SetResult(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 重新截图失败 - {ex.Message}");
                await ShowErrorAsync($"Failed to retake screenshot: {ex.Message}");
            }
        }

        /// <summary>
        /// 切换重命名输入框显示 / Toggle rename input visibility
        /// </summary>
        [RelayCommand]
        private void ToggleRenameInput()
        {
            ShowRenameInput = !ShowRenameInput;
            if (ShowRenameInput)
            {
                CustomFileName = FileName;
            }
        }

        /// <summary>
        /// 保存到选中的位置 / Save to selected location
        /// </summary>
        /// <param name="fileName">文件名 / File name</param>
        /// <returns>保存的文件路径 / Saved file path</returns>
        private async Task<string?> SaveToSelectedLocationAsync(string fileName)
        {
            try
            {
                switch (SelectedStorageLocation.Id)
                {
                    case "gallery":
                        return await SaveToGalleryAsync(fileName);
                    case "app_internal":
                        return await SaveToAppStorageAsync(fileName);
                    case "downloads":
                        return await SaveToDownloadsAsync(fileName);
                    case "custom":
                        return await SaveToCustomLocationAsync(fileName);
                    default:
                        return await SaveToAppStorageAsync(fileName);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 保存到选中位置失败 - {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 保存到相册 / Save to gallery
        /// </summary>
        private async Task<string?> SaveToGalleryAsync(string fileName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: 开始保存到相册");

#if ANDROID
                // Android平台：保存到Pictures/Screenshots文件夹
                var picturesPath = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryPictures)?.AbsolutePath;
                if (!string.IsNullOrEmpty(picturesPath))
                {
                    var screenshotsPath = Path.Combine(picturesPath, "Screenshots");
                    Directory.CreateDirectory(screenshotsPath);
                    var targetPath = Path.Combine(screenshotsPath, fileName);

                    File.Copy(ScreenshotPath, targetPath, true);

                    // 通知媒体扫描器更新相册
                    var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                    Android.Media.MediaScannerConnection.ScanFile(context, new[] { targetPath }, new[] { "image/png" }, null);

                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 已保存到相册: {targetPath}");
                    return targetPath;
                }
#endif
                // 其他平台或Android失败时，保存到应用存储
                System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: 相册保存不可用，使用应用存储");
                return await SaveToAppStorageAsync(fileName);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 保存到相册失败 - {ex.Message}");
                return await SaveToAppStorageAsync(fileName);
            }
        }

        /// <summary>
        /// 保存到应用存储 / Save to app storage
        /// </summary>
        private async Task<string?> SaveToAppStorageAsync(string fileName)
        {
            try
            {
                var targetPath = Path.Combine(_screenshotService.GetScreenshotDirectory(), fileName);

                if (ScreenshotPath != targetPath)
                {
                    File.Copy(ScreenshotPath, targetPath, true);
                    File.Delete(ScreenshotPath);
                }

                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 已保存到应用存储: {targetPath}");
                return targetPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 保存到应用存储失败 - {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 保存到下载文件夹 / Save to downloads folder
        /// </summary>
        private async Task<string?> SaveToDownloadsAsync(string fileName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: 开始保存到下载文件夹");

#if ANDROID
                // Android平台：保存到Download文件夹
                var downloadsPath = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads)?.AbsolutePath;
                if (!string.IsNullOrEmpty(downloadsPath))
                {
                    var targetPath = Path.Combine(downloadsPath, fileName);
                    File.Copy(ScreenshotPath, targetPath, true);

                    // 通知媒体扫描器
                    var context = Platform.CurrentActivity ?? Android.App.Application.Context;
                    Android.Media.MediaScannerConnection.ScanFile(context, new[] { targetPath }, new[] { "image/png" }, null);

                    System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 已保存到下载文件夹: {targetPath}");
                    return targetPath;
                }
                else
                {
                    // 如果Android下载路径不可用，回退到应用存储
                    System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: Android下载路径不可用，回退到应用存储");
                    return await SaveToAppStorageAsync(fileName);
                }
#else
                // 其他平台：使用用户文档文件夹
                var documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                var targetPath = Path.Combine(documentsPath, fileName);
                File.Copy(ScreenshotPath, targetPath, true);

                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 已保存到文档文件夹: {targetPath}");
                return targetPath;
#endif
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 保存到下载文件夹失败 - {ex.Message}");
                // 如果都失败，回退到应用存储
                return await SaveToAppStorageAsync(fileName);
            }
        }

        /// <summary>
        /// 保存到自定义位置 / Save to custom location
        /// </summary>
        private async Task<string?> SaveToCustomLocationAsync(string fileName)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: 开始选择自定义保存位置");

                // 使用DisplayActionSheet让用户选择保存方式
                var options = new string[] { "选择文件夹", "保存到下载文件夹", "保存到相册" };
                var result = await Application.Current!.MainPage!.DisplayActionSheet(
                    "选择保存位置", "取消", null, options);

                switch (result)
                {
                    case "选择文件夹":
                        return await SaveWithFolderPickerAsync(fileName);
                    case "保存到下载文件夹":
                        return await SaveToDownloadsAsync(fileName);
                    case "保存到相册":
                        return await SaveToGalleryAsync(fileName);
                    default:
                        System.Diagnostics.Debug.WriteLine("ScreenshotPreviewViewModel: 用户取消了自定义位置选择");
                        return null;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 自定义位置选择失败 - {ex.Message}");
                // 如果自定义选择失败，回退到应用存储
                return await SaveToAppStorageAsync(fileName);
            }
        }

        /// <summary>
        /// 使用文件夹选择器保存 / Save using folder picker
        /// </summary>
        private async Task<string?> SaveWithFolderPickerAsync(string fileName)
        {
            try
            {
                // 在.NET MAUI中，我们可以使用FileSaver来保存文件到用户选择的位置
                // 但由于FileSaver主要用于保存，我们使用一个替代方案

                // 先保存到临时位置
                var tempPath = Path.Combine(Path.GetTempPath(), fileName);
                File.Copy(ScreenshotPath, tempPath, true);

                // 使用Launcher.OpenAsync让用户选择如何处理文件
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(tempPath),
                    Title = "保存截图文件"
                });

                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 文件已通过系统分享保存: {tempPath}");
                return tempPath;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ScreenshotPreviewViewModel: 文件夹选择器保存失败 - {ex.Message}");
                // 如果失败，回退到应用存储
                return await SaveToAppStorageAsync(fileName);
            }
        }
    }

    /// <summary>
    /// 存储位置选项 / Storage location option
    /// </summary>
    public class StorageLocation
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public bool IsAvailable { get; set; } = true;
    }

    /// <summary>
    /// 截图结果 / Screenshot result
    /// </summary>
    public class ScreenshotResult
    {
        public bool Success { get; set; }
        public string FilePath { get; set; } = string.Empty;
        public string StorageLocation { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool ShouldRetake { get; set; } = false;
    }
}
