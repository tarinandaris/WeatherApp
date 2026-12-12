using Weather.Application.DTOS;

namespace Weather.Application.Interfaces
{
    public interface IWeatherService
    {
        Task<ExternalWeatherData?> GetCurrentWeatherAsync(string cityName, CancellationToken cancellationToken);
    }
}
