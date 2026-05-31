using SensorProject.DTOs;
using SensorProject.Models;

namespace SensorProject.Services
{
    public interface ISensorService
    {
        Task SaveReadingAsync(CreateReadingRequest request);
        Task<List<SensorReading>> GetAllReadingsAsync();
        Task<SensorReading?> GetByIdAsync(long readingId);
    }
}
