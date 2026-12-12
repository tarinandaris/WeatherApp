using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using Weather.Application.DTOS;
using Weather.Application.Interfaces;
using Weather.Infrastructure;

namespace Weather.Test
{
    // fake Weather service
    public class FakeWeatherService : IWeatherService
    {
        public Task<ExternalWeatherData?> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken)
        {
            if (cityName != "Jakarta")
            {
                return Task.FromResult<ExternalWeatherData?>(null);
            }

            return Task.FromResult<ExternalWeatherData?>(new ExternalWeatherData
            {
                CityName = "Jakarta",
                CountryCode = "ID",
                ObservedAtUtc = DateTime.UtcNow,
                TemperatureFahrenheit = 86,
                RelativeHumidity = 70,
                WindSpeed = 4,
                WindDirectionDegrees = 180,
                VisibilityMeters = 8000,
                PressureHpa = 1009,
                SkyConditions = "Clouds"
            });
        }
    }

    public class TestApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _databaseName = Guid.NewGuid().ToString();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // change SQLite with EF Core In-Memory
                var dbOptions = services.Single(d => d.ServiceType == typeof(DbContextOptions<WeatherDbContext>));
                services.Remove(dbOptions);
                services.AddDbContext<WeatherDbContext>(options => options.UseInMemoryDatabase(_databaseName));

                // change OpenWeatherMap with fake service
                var weatherServices = services.Where(d => d.ServiceType == typeof(IWeatherService)).ToList();
                foreach (var descriptor in weatherServices)
                {
                    services.Remove(descriptor);
                }
                services.AddScoped<IWeatherService, FakeWeatherService>();
            });
        }
    }

    public class ApiTests : IClassFixture<TestApiFactory>
    {
        private readonly HttpClient _client;

        public ApiTests(TestApiFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task GetCountries_ReturnsSeededCountries()
        {
            var countries = await _client.GetFromJsonAsync<List<CountryDto>>("/api/countries");

            Assert.NotNull(countries);
            Assert.Equal(5, countries!.Count);
        }

        [Fact]
        public async Task GetCities_ForIndonesia_ReturnsThreeCities()
        {
            var cities = await _client.GetFromJsonAsync<List<CityDto>>("/api/countries/ID/cities");

            Assert.NotNull(cities);
            Assert.Equal(3, cities!.Count);
        }

        [Fact]
        public async Task GetCities_UnknownCountry_Returns404()
        {
            var response = await _client.GetAsync("/api/countries/XX/cities");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetWeather_ReturnsFahrenheitAndCelsius()
        {
            var weather = await _client.GetFromJsonAsync<WeatherDto>("/api/weather/Jakarta");

            Assert.NotNull(weather);
            Assert.Equal(86, weather!.TemperatureFahrenheit);
            Assert.Equal(30, weather.TemperatureCelsius);
        }

        [Fact]
        public async Task PostNote_Valid_Returns201()
        {
            var response = await _client.PostAsJsonAsync("/api/weather/notes",
                new { CityName = "Jakarta", CountryCode = "ID", Content = "Sunny" });

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }

        [Fact]
        public async Task PostNote_Invalid_Returns400()
        {
            var response = await _client.PostAsJsonAsync("/api/weather/notes",
                new { CityName = "", CountryCode = "IDN", Content = "" });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}
