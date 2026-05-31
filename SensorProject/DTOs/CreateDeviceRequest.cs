using System.ComponentModel.DataAnnotations;

namespace SensorProject.DTOs
{
    public class CreateDeviceRequest
    {
        [Required]
        public string Name { get; set; }
        public string Building { get; set; }
        public string Room { get; set; }
        public int Type { get; set; }
        public int Status { get; set; }
    }
}
