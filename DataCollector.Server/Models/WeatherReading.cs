namespace DataCollector.Server.Models
{
    public class WeatherReading
    {
        public string City { get; set; } = string.Empty;

        public DateTimeOffset Timestamp { get; set; }

        public double Temperature { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
