using Microsoft.EntityFrameworkCore;
using SensorProject.Data;
using SensorProject.DTOs;
using SensorProject.Models;

namespace SensorProject.Repositories
{
    public class SensorRepository : ISensorRepository
    {
        private readonly SensorDbContext _context;
        public SensorRepository(SensorDbContext context)
        {
            _context = context;
        }
        public async Task SaveAsync(SensorReading reading)
        {
            _context.SensorReadings.Add(reading);
            await _context.SaveChangesAsync();
        }
        public async Task<List<SensorReading>> GetAllAsync()
        {
            return await _context.SensorReadings
                .OrderByDescending(x => x.ReadingTime)
                .ToListAsync();
        }
        public async Task<SensorReading?> GetByIdAsync(long readingId)
        {
            return await _context.SensorReadings.
                FirstOrDefaultAsync(x => x.ReadingId == readingId);
        }
        public async Task<List<Device>>GetAllDevicesAsync()
        {
            return await _context.Devices.ToListAsync();
        }
        public async Task<List<SensorReading>> GetAllReadingsAsync()
        {
            return await _context.SensorReadings.ToListAsync();
        }
        public async Task CreateDeviceAsync(Device device)
        {
            await _context.Devices.AddAsync(device);
            await _context.SaveChangesAsync();
        }
        public async Task<DeviceStatisticsResponse> GetDeviceStatisticsAsync()
        {
            var totalDevices = await _context.Devices.CountAsync();

            var activeDevices = await _context.Devices
                .CountAsync(x => x.Status == 1);

            var inactiveDevices = await _context.Devices
                .CountAsync(x => x.Status == 0);

            var totalReadings = await _context.SensorReadings.CountAsync();

            var averageReading = await _context.SensorReadings
                .AverageAsync(x => (double?)x.Temperature) ?? 0;

            return new DeviceStatisticsResponse
            {
                TotalDevices = totalDevices,
                ActiveDevices = activeDevices,
                InactiveDevices = inactiveDevices,
                TotalReadings = totalReadings,
                AverageReadingValue = averageReading
            };
        }
    }
}
