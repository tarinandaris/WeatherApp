using MediatR;
using Weather.Application.DTOS;

namespace Weather.Application.Queries
{
    public class GetCountriesQuery : IRequest<List<CountryDto>> { }
}
