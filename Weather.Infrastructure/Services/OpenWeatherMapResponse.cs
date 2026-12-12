using System.Text.Json.Serialization;

namespace Weather.Infrastructure.Services
{
    // Hanya field yang kita pakai dari JSON OpenWeatherMap
    public class OpenWeatherMapResponse
    {
        [JsonPropertyName("name")] 
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("dt")] 
        public long Dt { get; set; }

        [JsonPropertyName("visibility")] 
        public int Visibility { get; set; }

        [JsonPropertyName("main")] 
        public MainSection Main { get; set; } = new MainSection();

        [JsonPropertyName("wind")] 
        public WindSection Wind { get; set; } = new WindSection();

        [JsonPropertyName("sys")] 
        public SysSection Sys { get; set; } = new SysSection();

        [JsonPropertyName("weather")] 
        public List<WeatherSection> Weather { get; set; } = new List<WeatherSection>();

        public class MainSection
        {
            [JsonPropertyName("temp")] 
            public double Temp { get; set; }

            [JsonPropertyName("humidity")] 
            public int Humidity { get; set; }

            [JsonPropertyName("pressure")] 
            public int Pressure { get; set; }
        }

        public class WindSection
        {
            [JsonPropertyName("speed")] 
            public double Speed { get; set; }

            [JsonPropertyName("deg")] 
            public int Deg { get; set; }
        }

        public class SysSection
        {
            [JsonPropertyName("country")] 
            public string Country { get; set; } = string.Empty;
        }

        public class WeatherSection
        {
            [JsonPropertyName("main")] 
            public string Main { get; set; } = string.Empty;

            [JsonPropertyName("description")] 
            public string Description { get; set; } = string.Empty;
        }
    }
}
