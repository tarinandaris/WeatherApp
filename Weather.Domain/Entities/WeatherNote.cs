namespace Weather.Domain.Entities
{
    public class WeatherNote
    {
        public const int MaxContentLength = 500;

        public Guid Id { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
    }
}
