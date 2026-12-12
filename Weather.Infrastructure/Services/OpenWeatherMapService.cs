using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using Weather.Application.DTOS;
using Weather.Application.Interfaces;

namespace Weather.Infrastructure.Services
{
    public class OpenWeatherMapService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly OpenWeatherMapOptions _options;

        public OpenWeatherMapService(HttpClient httpClient, IOptions<OpenWeatherMapOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<ExternalWeatherData?> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken)
        {
            // units=imperial -> temperature in Fahrenheit, wind speed in mph
            var url = $"data/2.5/weather?q={Uri.EscapeDataString(cityName)}&units=imperial&appid={_options.ApiKey}";

            var response = await _httpClient.GetAsync(url, cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null; // City not found by OpenWeatherMap

            response.EnsureSuccessStatusCode();

            var body = await response.Content.ReadFromJsonAsync<OpenWeatherMapResponse>(cancellationToken: cancellationToken);
            if (body == null)
                return null;

            return new ExternalWeatherData
            {
                CityName = body.Name,
                CountryCode = body.Sys.Country,
                ObservedAtUtc = DateTimeOffset.FromUnixTimeSeconds(body.Dt).UtcDateTime,
                TemperatureFahrenheit = body.Main.Temp,
                RelativeHumidity = body.Main.Humidity,
                PressureHpa = body.Main.Pressure,
                WindSpeed = body.Wind.Speed,
                WindDirectionDegrees = body.Wind.Deg,
                VisibilityMeters = body.Visibility,
                SkyConditions = body.Weather.Count > 0 ? body.Weather[0].Main : string.Empty
            };
        }
    }
}
