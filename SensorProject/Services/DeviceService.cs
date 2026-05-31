using SensorProject.DTOs;
using SensorProject.Models;
using SensorProject.Repositories;

namespace SensorProject.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly ISensorRepository _repository;
        public DeviceService(ISensorRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateDeviceAsync(CreateDeviceRequest request)
        {
            var device = new Device
            {
                DeviceName = request.Name,
                Building = request.Building,
                Room = request.Room,
                DeviceType = request.Type,
                Status = request.Status
            };
            await _repository.CreateDeviceAsync(device);
        }

        public async Task<List<Device>>GetAllDevicesAsync()
        {
            return await _repository.GetAllDevicesAsync();
        }
        public async Task<DeviceStatisticsResponse> GetDeviceStatisticsAsync()
        {
            return await _repository.GetDeviceStatisticsAsync();
        }
    }
}
