using DataCollector.Server.Hubs;
using Microsoft.AspNetCore.SignalR;

using DataCollector.Server.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace DataCollector.Server.Services
{
    public class WeatherPollingService : BackgroundService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHubContext<WeatherHub> _hubContext;

        public WeatherPollingService(IHttpClientFactory httpClientFactory, IHubContext<WeatherHub> hubContext)
        {
            _httpClientFactory = httpClientFactory;
            _hubContext = hubContext;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            throw new NotImplementedException();
        }
    }
}
