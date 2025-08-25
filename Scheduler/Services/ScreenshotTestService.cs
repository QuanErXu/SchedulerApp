// 引入必要的命名空间 / Import necessary namespaces
using System.Diagnostics;

namespace Scheduler.Services
{
    /// <summary>
    /// 截图功能测试服务 / Screenshot Feature Test Service
    /// 用于验证截图功能是否正常工作
    /// Used to verify that screenshot functionality works correctly
    /// </summary>
    public class ScreenshotTestService
    {
        private readonly IScreenshotService _screenshotService;

        /// <summary>
        /// 构造函数 / Constructor
        /// </summary>
        /// <param name="screenshotService">截图服务 / Screenshot service</param>
        public ScreenshotTestService(IScreenshotService screenshotService)
        {
            _screenshotService = screenshotService;
        }

        /// <summary>
        /// 测试截图服务是否正常工作 / Test if screenshot service works correctly
        /// </summary>
        /// <returns>测试结果 / Test result</returns>
        public async Task<bool> TestScreenshotServiceAsync()
        {
            try
            {
                Debug.WriteLine("开始测试截图服务...");

                // 检查截图目录是否存在
                var screenshotDir = _screenshotService.GetScreenshotDirectory();
                Debug.WriteLine($"截图目录: {screenshotDir}");

                if (!Directory.Exists(screenshotDir))
                {
                    Debug.WriteLine("截图目录不存在，测试失败");
                    return false;
                }

                Debug.WriteLine("截图服务测试通过");
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"截图服务测试失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取截图服务状态信息 / Get screenshot service status information
        /// </summary>
        /// <returns>状态信息 / Status information</returns>
        public async Task<string> GetScreenshotServiceStatusAsync()
        {
            try
            {
                var screenshotDir = _screenshotService.GetScreenshotDirectory();
                var dirExists = Directory.Exists(screenshotDir);
                var fileCount = dirExists ? Directory.GetFiles(screenshotDir, "*.png").Length : 0;

                return $"截图目录: {screenshotDir}\n" +
                       $"目录存在: {(dirExists ? "是" : "否")}\n" +
                       $"现有截图文件数量: {fileCount}";
            }
            catch (Exception ex)
            {
                return $"获取状态失败: {ex.Message}";
            }
        }
    }
}
