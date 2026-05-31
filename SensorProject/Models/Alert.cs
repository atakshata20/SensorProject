namespace SensorProject.Models
{
    public class Alert
    {
        public long AlertId { get; set; }
        public int DeviceId { get; set; }
        public double ThresholdValue { get; set; }
        public double ActualValue { get; set; }
        public string AlertMessage { get; set; } = string.Empty;
        public DateTime CreatedOn { get; set; }
    }
}
