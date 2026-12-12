namespace Weather.Infrastructure.Services
{
    public class OpenWeatherMapOptions
    {
        public const string SectionName = "OpenWeatherMap";

        public string BaseUrl { get; set; } = "https://api.openweathermap.org/";
        public string ApiKey { get; set; } = string.Empty;
    }
}
