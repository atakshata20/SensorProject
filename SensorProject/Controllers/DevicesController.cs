using Microsoft.AspNetCore.Mvc;
using SensorProject.DTOs;
using SensorProject.Services;

namespace SensorProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevicesController : ControllerBase
    {
        private readonly IDeviceService _deviceService;
        //private readonly IDeviceService _sensorService;
        public DevicesController( IDeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDevices()
        {
            var devices =
                await _deviceService.GetAllDevicesAsync();

            return Ok(devices);
        }
        //[HttpGet("device/{deviceId}")]
        //public async Task<IActionResult> GetByDeviceId(int deviceId)
        //{
        //    var readings = await _deviceService.GetReadingsByDeviceIdAsync(deviceId);
        //
        //    if (readings == null || !readings.Any())
        //    {
        //        return NotFound("No readings found for this device.");
        //    }
        //
        //    return Ok(readings);
        //}

        [HttpPost]
        public async Task<IActionResult> CreateDevice([FromBody] CreateDeviceRequest request)
        {
            await _deviceService.CreateDeviceAsync(request);
            return Ok(new
            {
                Message = "Device created successfully"
            });
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics = await _deviceService.GetDeviceStatisticsAsync();

            return Ok(statistics);
        }
    }
}
