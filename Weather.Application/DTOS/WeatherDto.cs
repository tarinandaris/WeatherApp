namespace Weather.Application.DTOS
{
    public class WeatherDto
    {
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime TimeUtc { get; set; }
        public double WindSpeed { get; set; }
        public int WindDirection { get; set; }
        public int Visibility { get; set; }
        public int Pressure { get; set; }
        public string SkyConditions { get; set; } = string.Empty;
        public double TemperatureFahrenheit { get; set; }
        public double TemperatureCelsius { get; set; }
        public double DewPointFahrenheit { get; set; }
        public double DewPointCelsius { get; set; }
        public int RelativeHumidity { get; set; }
    }
}
