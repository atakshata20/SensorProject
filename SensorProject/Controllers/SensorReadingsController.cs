using Microsoft.AspNetCore.Mvc;
using SensorProject.DTOs;
using SensorProject.Services;

namespace SensorProject.Controllers
{
    [ApiController]
    [Route("api/readings")]
    public class SensorReadingsController
        : ControllerBase
    {
        private readonly ISensorService _service;
        //private readonly ISensorService _sensorService;

        public SensorReadingsController(
            ISensorService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            CreateReadingRequest request)
        {
            await _service.SaveReadingAsync(
                request);

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //var readings = await _sensorService.GetAllReadingsAsync();
            var readings = await _service.GetAllReadingsAsync();

            return Ok(readings);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var reading = await _service.GetByIdAsync(id);
            if (reading == null)
            {
                return NotFound(
                    $"Reading with Id {id} not found");
            }
            return Ok(reading);
        }
    }
}