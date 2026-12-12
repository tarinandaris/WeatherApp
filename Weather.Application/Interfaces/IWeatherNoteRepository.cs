using Weather.Domain.Entities;

namespace Weather.Application.Interfaces
{
    public interface IWeatherNoteRepository
    {
        Task AddAsync(WeatherNote note, CancellationToken cancellationToken);
    }
}
