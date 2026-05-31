using Microsoft.EntityFrameworkCore;
using SensorProject.Data;
using SensorProject.Models;

namespace SensorProject.Repositories
{
    public class DeviceRepository : IDeviceRepository
    {
        private readonly SensorDbContext _context;
        public DeviceRepository(SensorDbContext context)
        {
            _context = context;
        }
        public async Task AddDeviceAsync(Device device)
        {
            _context.Devices.Add(device);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Device>> GetAllDevicesAsync()
        {
            return await _context.Devices.OrderBy(x => x.DeviceName).ToListAsync();
        }
    
    }
}
