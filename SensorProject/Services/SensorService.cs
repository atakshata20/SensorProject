using SensorProject.Data;
using SensorProject.DTOs;
using SensorProject.Models;
using SensorProject.Repositories;

namespace SensorProject.Services
{
    public class SensorService : ISensorService
    {
        private readonly ISensorRepository _repository;
        public SensorService(
        ISensorRepository repository)
        {
            _repository = repository;
        }
        public async Task SaveReadingAsync(CreateReadingRequest request)
        {
            if (request.DeviceId <= 0)
            {
                throw new Exception( "Invalid Device" );
            }
            var reading =
                new SensorReading
                {
                    DeviceId = request.DeviceId,
                    ReadingTime = DateTime.UtcNow,
                    Temperature = request.Temperature,
                    Humidity = request.Humidity,
                    Pressure = request.Pressure
                };

            await _repository.SaveAsync(reading);

            // Alert Logic

            if (reading.Temperature > 75)
            {
                // Generate Alert
            }
        }
        public async Task<List<SensorReading>> GetAllReadingsAsync()
        {
            return await _repository.GetAllAsync();
        }
        public async Task<SensorReading?> GetByIdAsync(long readingId)
        {
            return await _repository.GetByIdAsync(readingId);
        }
    }
}
