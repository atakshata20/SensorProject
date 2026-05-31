using SensorProject.DTOs;
using SensorProject.Models;

namespace SensorProject.Services
{
    public interface IDeviceService
    {
        Task CreateDeviceAsync(CreateDeviceRequest request);
        Task<List<Device>> GetAllDevicesAsync();
        Task<DeviceStatisticsResponse> GetDeviceStatisticsAsync();
    }
}
