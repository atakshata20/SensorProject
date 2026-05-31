using System.ComponentModel.DataAnnotations;

namespace SensorProject.Models
{
    public class Device
    {
        //[keyAttribute]
        public int DeviceId { get; set; }
        public string DeviceCode { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public int DeviceType { get; set; }
        public string Building { get; set; }
        public string Room { get; set; }
        public bool IsActive { get; set; }
        public int Status { get; set; }   // 1 = Active, 0 = Inactive
    }
}
