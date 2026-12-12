namespace Weather.Application.DTOS
{
    public class ExternalWeatherData
    {
        public string CityName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public DateTime ObservedAtUtc { get; set; }
        public double TemperatureFahrenheit { get; set; }
        public int RelativeHumidity { get; set; }   // %
        public double WindSpeed { get; set; }       // mph
        public int WindDirectionDegrees { get; set; }
        public int VisibilityMeters { get; set; }
        public int PressureHpa { get; set; }
        public string SkyConditions { get; set; } = string.Empty;
    }
}
