using SensorProject.DTOs;
using SensorProject.Models;

namespace SensorProject.Repositories
{
    public interface ISensorRepository
    {
        Task SaveAsync(SensorReading reading);
        Task<List<SensorReading>> GetAllAsync();
        Task<SensorReading?> GetByIdAsync(long readingId);
        Task<List<SensorReading>> GetAllReadingsAsync();
        Task<List<Device>> GetAllDevicesAsync();
        Task CreateDeviceAsync(Device device);
        Task<DeviceStatisticsResponse> GetDeviceStatisticsAsync();
    }
}
