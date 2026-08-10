using DataCollector.Server.Models;
using DataCollector.Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace DataCollector.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly WeatherCache _weatherCache;

        public WeatherController(WeatherCache weatherCache)
        {
            _weatherCache = weatherCache;
        }

        [HttpGet("{city}/latest")]
        public ActionResult<WeatherReading> GetLatest(string city)
        {
            if (_weatherCache.TryGet(city, out var reading) && reading is not null)
            {
                return Ok(reading);
            }

            return NotFound();
        }
    }
}
