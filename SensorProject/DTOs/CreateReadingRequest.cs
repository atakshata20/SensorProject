namespace SensorProject.DTOs
{
    public class CreateReadingRequest
    {
        public int DeviceId { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double Pressure { get; set; }
        //public int Status { get; set; }
    }
}
