using SensorProject.Models;

namespace SensorProject.Repositories
{
    public interface IDeviceRepository
    {
        Task AddDeviceAsync(Device device);
        Task<List<Device>>GetAllDevicesAsync();
    }
}
