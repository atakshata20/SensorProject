namespace SensorProject.DTOs
{
    public class DeviceStatisticsResponse
    {
        public int TotalDevices { get; set; }
        public int ActiveDevices { get; set; }
        public int InactiveDevices { get; set; }
        public int TotalReadings { get; set; }
        public double AverageReadingValue { get; set; }
    }
}
