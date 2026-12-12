using Microsoft.EntityFrameworkCore;
using Weather.Application.Interfaces;
using Weather.Domain.Entities;

namespace Weather.Infrastructure.Repositories
{
    public class CountryRepository : ICountryRepository
    {
        private readonly WeatherDbContext _context;

        public CountryRepository(WeatherDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Country>> GetAllAsync(CancellationToken cancellationToken) =>
            await _context.Countries
                .AsNoTracking()          // required by the brief for all reads
                .OrderBy(c => c.Name)
                .ToListAsync(cancellationToken);

        public Task<Country?> GetByCodeAsync(string countryCode, CancellationToken cancellationToken)
        {
            var code = countryCode.Trim().ToUpperInvariant();
            return _context.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.Code == code, cancellationToken);
        }

        public Task<bool> ExistsAsync(string countryCode, CancellationToken cancellationToken)
        {
            var code = countryCode.Trim().ToUpperInvariant();
            return _context.Countries.AsNoTracking().AnyAsync(c => c.Code == code, cancellationToken);
        }
    }


}
