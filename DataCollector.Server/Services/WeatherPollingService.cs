using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using DataCollector.Server.Constants;
using DataCollector.Server.Hubs;
using DataCollector.Server.Models;
using Microsoft.AspNetCore.SignalR;

namespace DataCollector.Server.Services
{
    public class WeatherPollingService : BackgroundService
    {
        private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(10);

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHubContext<WeatherHub> _hubContext;
        private readonly WeatherCache _weatherCache;
        private readonly ILogger<WeatherPollingService> _logger;

        public WeatherPollingService(
            IHttpClientFactory httpClientFactory,
            IHubContext<WeatherHub> hubContext,
            WeatherCache weatherCache,
            ILogger<WeatherPollingService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _hubContext = hubContext;
            _weatherCache = weatherCache;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(PollInterval);
            var cities = CityCatalog.Cities;
            var cityIndex = 0;

            do
            {
                var city = cities[cityIndex];
                cityIndex = (cityIndex + 1) % cities.Count;

                try
                {
                    var reading = await FetchWeatherAsync(city, stoppingToken);

                    _weatherCache.Set(reading);

                    await _hubContext.Clients.All.SendAsync(
                        "ReceiveWeatherUpdate", reading, cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to fetch weather for {City}", city.Name);
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task<WeatherReading> FetchWeatherAsync(CityInfo city, CancellationToken cancellationToken)
        {
            var httpClient = _httpClientFactory.CreateClient();

            var requestUri = string.Create(CultureInfo.InvariantCulture,
                $"https://api.open-meteo.com/v1/forecast?latitude={city.Latitude}&longitude={city.Longitude}&current=temperature_2m,weather_code");

            var response = await httpClient.GetFromJsonAsync<OpenMeteoResponse>(requestUri, cancellationToken)
                ?? throw new InvalidOperationException("Open-Meteo returned an empty response.");

            return new WeatherReading
            {
                City = city.Name,
                Timestamp = DateTimeOffset.UtcNow,
                Temperature = response.Current.Temperature2m,
                Status = WeatherCodeMap.ToStatus(response.Current.WeatherCode)
            };
        }

        private class OpenMeteoResponse
        {
            [JsonPropertyName("current")]
            public required CurrentWeather Current { get; set; }
        }

        private class CurrentWeather
        {
            [JsonPropertyName("temperature_2m")]
            public double Temperature2m { get; set; }

            [JsonPropertyName("weather_code")]
            public int WeatherCode { get; set; }
        }
    }
}

