using System.Collections.Concurrent;
using DataCollector.Server.Models;

namespace DataCollector.Server.Services
{
    public class WeatherCache
    {
        private readonly ConcurrentDictionary<string, WeatherReading> _latestByCity = new();

        public void Set(WeatherReading reading)
        {
            _latestByCity[reading.City] = reading;
        }

        public bool TryGet(string city, out WeatherReading? reading)
        {
            return _latestByCity.TryGetValue(city, out reading);
        }
    }
}
