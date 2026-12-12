using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Moq;
using Weather.Application.Commands;
using Weather.Application.DTOS;
using Weather.Application.Handlers;
using Weather.Application.Interfaces;
using Weather.Application.Queries;
using Weather.Infrastructure;
using Weather.Infrastructure.Repositories;

namespace Weather.Test
{
    public class HandlerTests
    {
        // Query handlers: dependency mock with Moq

        [Fact]
        public async Task GetWeather_ConvertsFahrenheitToCelsius()
        {
            var weatherService = new Mock<IWeatherService>();
            weatherService
                .Setup(s => s.GetCurrentWeatherAsync("Jakarta", It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ExternalWeatherData
                {
                    CityName = "Jakarta",
                    CountryCode = "ID",
                    ObservedAtUtc = new DateTime(2026, 12, 11, 0, 0, 0, DateTimeKind.Utc),
                    TemperatureFahrenheit = 212,
                    RelativeHumidity = 100,
                    WindSpeed = 5,
                    WindDirectionDegrees = 90,
                    VisibilityMeters = 10000,
                    PressureHpa = 1010,
                    SkyConditions = "Clouds"
                });

            var handler = new GetWeatherQueryHandler(weatherService.Object);

            var result = await handler.Handle(new GetWeatherQuery { CityName = "Jakarta" }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal(212, result!.TemperatureFahrenheit);
            Assert.Equal(100, result.TemperatureCelsius);
            Assert.Equal("Clouds", result.SkyConditions);
            Assert.Equal("ID", result.Country);
        }

        [Fact]
        public async Task GetWeather_UnknownCity_ReturnsNull()
        {
            var weatherService = new Mock<IWeatherService>();
            weatherService
                .Setup(s => s.GetCurrentWeatherAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ExternalWeatherData?)null);

            var handler = new GetWeatherQueryHandler(weatherService.Object);

            var result = await handler.Handle(new GetWeatherQuery { CityName = "Atlantis" }, CancellationToken.None);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetCities_UnknownCountry_ReturnsNull_AndDoesNotQueryCities()
        {
            var countryRepository = new Mock<ICountryRepository>();
            countryRepository
                .Setup(r => r.ExistsAsync("XX", It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);
            var cityRepository = new Mock<ICityRepository>();

            var handler = new GetCitiesByCountryQueryHandler(countryRepository.Object, cityRepository.Object);

            var result = await handler.Handle(new GetCitiesByCountryQuery { CountryCode = "XX" }, CancellationToken.None);

            Assert.Null(result);
            cityRepository.Verify(r => r.GetByCountryCodeAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        // ---------- Command handler: EF Core In-Memory ----------

        private static WeatherDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<WeatherDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // new Db for every test
                .Options;

            return new WeatherDbContext(options);
        }

        private static CreateWeatherNoteCommandHandler CreateHandler(WeatherDbContext context)
        {
            var repository = new WeatherNoteRepository(context);
            var validator = new CreateWeatherNoteCommand.CreateWeatherNoteCommandValidator();
            return new CreateWeatherNoteCommandHandler(repository, validator);
        }

        [Fact]
        public async Task CreateNote_PersistsNote()
        {
            using var context = CreateInMemoryContext();
            var handler = CreateHandler(context);

            var id = await handler.Handle(new CreateWeatherNoteCommand
            {
                CityName = " Jakarta ",
                CountryCode = "id",
                Content = "Heavy rain"
            }, CancellationToken.None);

            Assert.NotEqual(Guid.Empty, id);

            var saved = await context.WeatherNotes.AsNoTracking().SingleAsync();
            Assert.Equal(id, saved.Id);
            Assert.Equal("Jakarta", saved.CityName);  // trim
            Assert.Equal("ID", saved.CountryCode);    // uppercase
            Assert.Equal("Heavy rain", saved.Content);
        }

        [Fact]
        public async Task CreateNote_InvalidCommand_ThrowsAndSavesNothing()
        {
            using var context = CreateInMemoryContext();
            var handler = CreateHandler(context);

            await Assert.ThrowsAsync<ValidationException>(() => handler.Handle(new CreateWeatherNoteCommand
            {
                CityName = "",
                CountryCode = "IDN",
                Content = ""
            }, CancellationToken.None));

            Assert.Equal(0, await context.WeatherNotes.CountAsync());
        }
    }
}
