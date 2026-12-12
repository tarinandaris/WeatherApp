using MediatR;
using Weather.Application.DTOS;

namespace Weather.Application.Queries;

public class GetCitiesByCountryQuery : IRequest<List<CityDto>?>
{
    public string CountryCode { get; set; } = string.Empty;
}
