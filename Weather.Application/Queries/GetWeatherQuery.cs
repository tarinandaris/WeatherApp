using MediatR;
using Weather.Application.DTOS;

namespace Weather.Application.Queries;
public class GetWeatherQuery : IRequest<WeatherDto?>
{
    public string CityName { get; set; } = string.Empty;
}

