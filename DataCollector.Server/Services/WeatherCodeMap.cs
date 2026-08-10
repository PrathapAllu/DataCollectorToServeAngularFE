namespace DataCollector.Server.Services
{
    // Maps Open-Meteo's WMO weather_code values to a short human-readable status.
    // Reference: https://open-meteo.com/en/docs (WMO Weather interpretation codes)
    public static class WeatherCodeMap
    {
        public static string ToStatus(int weatherCode) => weatherCode switch
        {
            0 => "Clear sky",
            1 or 2 or 3 => "Partly cloudy",
            45 or 48 => "Fog",
            51 or 53 or 55 => "Drizzle",
            56 or 57 => "Freezing drizzle",
            61 or 63 or 65 => "Rain",
            66 or 67 => "Freezing rain",
            71 or 73 or 75 => "Snow",
            77 => "Snow grains",
            80 or 81 or 82 => "Rain showers",
            85 or 86 => "Snow showers",
            95 => "Thunderstorm",
            96 or 99 => "Thunderstorm with hail",
            _ => "Unknown"
        };
    }
}
