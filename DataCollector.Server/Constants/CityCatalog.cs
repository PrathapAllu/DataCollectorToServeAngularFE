namespace DataCollector.Server.Constants
{
    public record CityInfo(string Name, double Latitude, double Longitude);

    public static class CityCatalog
    {
        public static IReadOnlyList<CityInfo> Cities { get; } = new List<CityInfo>
        {
            new("New York", 40.7128, -74.0060),
            new("Los Angeles", 34.0522, -118.2437),
            new("Chicago", 41.8781, -87.6298),
            new("Houston", 29.7604, -95.3698),
            new("Phoenix", 33.4484, -112.0740),
            new("Philadelphia", 39.9526, -75.1652),
            new("San Antonio", 29.4241, -98.4936),
            new("San Diego", 32.7157, -117.1611),
            new("Dallas", 32.7767, -96.7970),
            new("San Jose", 37.3382, -121.8863),
            new("Austin", 30.2672, -97.7431),
            new("Jacksonville", 30.3322, -81.6557),
            new("Fort Worth", 32.7555, -97.3308),
            new("Columbus", 39.9612, -82.9988),
            new("Indianapolis", 39.7684, -86.1581),
            new("Charlotte", 35.2271, -80.8431),
            new("Seattle", 47.6062, -122.3321),
            new("Denver", 39.7392, -104.9903),
            new("Washington", 38.9072, -77.0369),
            new("Nashville", 36.1627, -86.7816),
            new("Oklahoma City", 35.4676, -97.5164),
            new("El Paso", 31.7619, -106.4850),
            new("Boston", 42.3601, -71.0589),
            new("Portland", 45.5152, -122.6784),
            new("Las Vegas", 36.1699, -115.1398),
            new("Detroit", 42.3314, -83.0458),
            new("Memphis", 35.1495, -90.0490),
            new("Louisville", 38.2527, -85.7585),
            new("Baltimore", 39.2904, -76.6122),
            new("Milwaukee", 43.0389, -87.9065),
            new("Albuquerque", 35.0844, -106.6504),
            new("Tucson", 32.2226, -110.9747),
            new("Fresno", 36.7378, -119.7871),
            new("Sacramento", 38.5816, -121.4944),
            new("Kansas City", 39.0997, -94.5786),
            new("Mesa", 33.4152, -111.8315),
            new("Atlanta", 33.7490, -84.3880),
            new("Omaha", 41.2565, -95.9345),
            new("Colorado Springs", 38.8339, -104.8214),
            new("Raleigh", 35.7796, -78.6382),
            new("Miami", 25.7617, -80.1918),
            new("Long Beach", 33.7701, -118.1937),
            new("Virginia Beach", 36.8529, -75.9780),
            new("Oakland", 37.8044, -122.2712),
            new("Minneapolis", 44.9778, -93.2650),
            new("Tulsa", 36.1540, -95.9928),
            new("Tampa", 27.9506, -82.4572),
            new("Arlington", 32.7357, -97.1081),
            new("New Orleans", 29.9511, -90.0715),
            new("Wichita", 37.6872, -97.3301)
        };
    }
}
