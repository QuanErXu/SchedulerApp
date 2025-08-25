using Scheduler.Models;

namespace Scheduler.Services
{
    /// <summary>
    /// 地址管理服务 / Address Management Service
    /// 提供地址信息的管理功能，包括获取、保存、删除地址等操作
    /// Provides address information management functionality including get, save, delete operations
    /// </summary>
    public class AddressService
    {
        private readonly DatabaseService _databaseService;

        /// <summary>
        /// 构造函数 / Constructor
        /// </summary>
        /// <param name="databaseService">数据库服务实例 / Database service instance</param>
        public AddressService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        /// <summary>
        /// 获取所有活跃的地址列表 / Get all active addresses
        /// </summary>
        /// <returns>按使用频率和最后使用时间排序的地址列表 / Address list sorted by usage frequency and last used time</returns>
        public async Task<List<Address>> GetAddressesAsync()
        {
            try
            {
                var addresses = await _databaseService.GetAddressesAsync();
                
                // 如果没有地址，创建一些默认地址
                // If no addresses exist, create some default addresses
                if (!addresses.Any())
                {
                    await CreateDefaultAddressesAsync();
                    addresses = await _databaseService.GetAddressesAsync();
                }

                return addresses;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取地址列表失败: {ex.Message}");
                return new List<Address>();
            }
        }

        /// <summary>
        /// 获取默认地址 / Get default address
        /// </summary>
        /// <returns>默认地址，如果没有则返回第一个地址 / Default address, or first address if no default</returns>
        public async Task<Address?> GetDefaultAddressAsync()
        {
            try
            {
                var addresses = await GetAddressesAsync();
                return addresses.FirstOrDefault(a => a.IsDefault) ?? addresses.FirstOrDefault();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取默认地址失败: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 保存地址信息 / Save address information
        /// </summary>
        /// <param name="address">要保存的地址对象 / Address object to save</param>
        /// <returns>保存的地址ID / Saved address ID</returns>
        public async Task<int> SaveAddressAsync(Address address)
        {
            try
            {
                return await _databaseService.SaveAddressAsync(address);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"保存地址失败: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 更新地址使用记录 / Update address usage record
        /// </summary>
        /// <param name="addressId">地址ID / Address ID</param>
        public async Task UpdateAddressUsageAsync(int addressId)
        {
            try
            {
                await _databaseService.UpdateAddressUsageAsync(addressId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"更新地址使用记录失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 删除地址 / Delete address
        /// </summary>
        /// <param name="addressId">地址ID / Address ID</param>
        public async Task<bool> DeleteAddressAsync(int addressId)
        {
            try
            {
                var result = await _databaseService.DeleteAddressAsync(addressId);
                return result > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"删除地址失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 设置默认地址 / Set default address
        /// </summary>
        /// <param name="addressId">地址ID / Address ID</param>
        public async Task<bool> SetDefaultAddressAsync(int addressId)
        {
            try
            {
                return await _databaseService.SetDefaultAddressAsync(addressId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"设置默认地址失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 创建默认地址 / Create default addresses
        /// </summary>
        private async Task CreateDefaultAddressesAsync()
        {
            try
            {
                var defaultAddresses = new List<Address>
                {
                    new Address
                    {
                        Name = "家庭地址",
                        DetailedAddress = "请设置您的家庭地址",
                        AddressType = "家庭",
                        IsDefault = true,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    },
                    new Address
                    {
                        Name = "工作地址",
                        DetailedAddress = "请设置您的工作地址",
                        AddressType = "工作",
                        IsDefault = false,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    }
                };

                foreach (var address in defaultAddresses)
                {
                    await _databaseService.SaveAddressAsync(address);
                }

                System.Diagnostics.Debug.WriteLine("默认地址创建成功");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"创建默认地址失败: {ex.Message}");
            }
        }
    }
}
