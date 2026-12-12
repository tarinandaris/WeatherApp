using Microsoft.EntityFrameworkCore;
using Weather.Application.Interfaces;
using Weather.Domain.Entities;

namespace Weather.Infrastructure.Repositories;

public class CityRepository : ICityRepository
{
    private readonly WeatherDbContext _context;

    public CityRepository(WeatherDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<City>> GetByCountryCodeAsync(string countryCode, CancellationToken cancellationToken)
    {
        var code = countryCode.Trim().ToUpperInvariant();
        return await _context.Cities
            .AsNoTracking()
            .Where(c => c.CountryCode == code)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }
}
