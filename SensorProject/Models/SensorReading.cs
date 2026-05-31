using System.ComponentModel.DataAnnotations;

namespace SensorProject.Models
{
    public class SensorReading
    {
        [Key] 
        public long ReadingId { get; set; }
        public int DeviceId { get; set; }
        public DateTime ReadingTime { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double Pressure { get; set; }
        //public int Status { get; set; }
    }
}
