namespace Scheduler.Helpers
{
    /// <summary>
    /// 服务帮助类 - 用于在ViewModel中获取服务实例
    /// Service Helper - for getting service instances in ViewModels
    /// </summary>
    public static class ServiceHelper
    {
        /// <summary>
        /// 获取指定类型的服务实例
        /// Get service instance of specified type
        /// </summary>
        /// <typeparam name="T">服务类型</typeparam>
        /// <returns>服务实例，如果未找到则返回null</returns>
        public static T? GetService<T>() where T : class
        {
            try
            {
                // 从MAUI的服务容器中获取服务
                return Application.Current?.Handler?.MauiContext?.Services?.GetService<T>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ServiceHelper: 获取服务 {typeof(T).Name} 失败 - {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 获取必需的服务实例（如果未找到会抛出异常）
        /// Get required service instance (throws exception if not found)
        /// </summary>
        /// <typeparam name="T">服务类型</typeparam>
        /// <returns>服务实例</returns>
        /// <exception cref="InvalidOperationException">当服务未找到时抛出</exception>
        public static T GetRequiredService<T>() where T : class
        {
            var service = GetService<T>();
            if (service == null)
            {
                throw new InvalidOperationException($"Required service {typeof(T).Name} not found");
            }
            return service;
        }
    }
}
