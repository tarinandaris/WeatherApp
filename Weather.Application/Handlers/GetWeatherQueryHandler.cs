using MediatR;
using Weather.Application.DTOS;
using Weather.Application.Interfaces;
using Weather.Application.Queries;
using Weather.Domain.ValueObjects;

namespace Weather.Application.Handlers
{
    public class GetWeatherQueryHandler : IRequestHandler<GetWeatherQuery, WeatherDto?>
    {
        private readonly IWeatherService _weatherService;

        public GetWeatherQueryHandler(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public async Task<WeatherDto?> Handle(GetWeatherQuery request, CancellationToken cancellationToken)
        {
            var data = await _weatherService.GetCurrentWeatherAsync(request.CityName, cancellationToken);
            if (data == null)
            {
                return null;
            }

            var temperature = Temperature.FromFahrenheit(data.TemperatureFahrenheit);
            var dewPoint = temperature.DewPoint(data.RelativeHumidity);

            return new WeatherDto
            {
                City = data.CityName,
                Country = data.CountryCode,
                TimeUtc = data.ObservedAtUtc,
                WindSpeed = data.WindSpeed,
                WindDirection = data.WindDirectionDegrees,
                Visibility = data.VisibilityMeters,
                Pressure = data.PressureHpa,
                SkyConditions = data.SkyConditions,
                TemperatureFahrenheit = Math.Round(temperature.Fahrenheit, 1),
                TemperatureCelsius = Math.Round(temperature.Celsius, 1),
                DewPointFahrenheit = Math.Round(dewPoint.Fahrenheit, 1),
                DewPointCelsius = Math.Round(dewPoint.Celsius, 1),
                RelativeHumidity = data.RelativeHumidity
            };
        }
    }
}
