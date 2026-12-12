using Weather.Domain.Entities;

namespace Weather.Application.Interfaces
{
    public interface ICountryRepository
    {
        Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken cancellationToken);
        Task<Country?> GetByCodeAsync(string countryCode, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(string countryCode, CancellationToken cancellationToken);
    }
}
