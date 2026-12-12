using Weather.Domain.Entities;

namespace Weather.Application.Interfaces
{
    public interface ICityRepository
    {
        Task<IReadOnlyList<City>> GetByCountryCodeAsync(string countryCode, CancellationToken cancellationToken);
    }
}
