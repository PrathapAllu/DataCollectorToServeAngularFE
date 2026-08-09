using DataCollector.Server.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataCollector.Server.Models
{
    public class WeatherReading
    {
        public String City { get; set; }

        public DateTime DateTime { get; set; }

        public double Temperature { get; set; }

        public string Status { get; set; }
    }
}
