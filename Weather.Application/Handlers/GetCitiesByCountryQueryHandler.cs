using MediatR;
using Weather.Application.DTOS;
using Weather.Application.Interfaces;
using Weather.Application.Queries;

namespace Weather.Application.Handlers;

public class GetCitiesByCountryQueryHandler : IRequestHandler<GetCitiesByCountryQuery, List<CityDto>?>
{
    private readonly ICountryRepository _countryRepository;
    private readonly ICityRepository _cityRepository;

    public GetCitiesByCountryQueryHandler(ICountryRepository countryRepository, ICityRepository cityRepository)
    {
        _countryRepository = countryRepository;
        _cityRepository = cityRepository;
    }

    public async Task<List<CityDto>?> Handle(GetCitiesByCountryQuery request, CancellationToken cancellationToken)
    {
        if (!await _countryRepository.ExistsAsync(request.CountryCode, cancellationToken))
            return null;

        var cities = await _cityRepository.GetByCountryCodeAsync(request.CountryCode, cancellationToken);
        return cities.Select(c => new CityDto { Id = c.Id, Name = c.Name, CountryCode = c.CountryCode }).ToList();
    }
}
