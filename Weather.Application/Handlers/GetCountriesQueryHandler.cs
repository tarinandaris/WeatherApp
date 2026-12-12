using MediatR;
using Weather.Application.DTOS;
using Weather.Application.Interfaces;
using Weather.Application.Queries;

namespace Weather.Application.Handlers
{
    public class GetCountriesQueryHandler : IRequestHandler<GetCountriesQuery, List<CountryDto>>
    {
        private readonly ICountryRepository _repository;

        public GetCountriesQueryHandler(ICountryRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CountryDto>> Handle(GetCountriesQuery request, CancellationToken cancellationToken)
        {
            var countries = await _repository.GetAllAsync(cancellationToken);
            return countries.Select(c => new CountryDto { Code = c.Code, Name = c.Name }).ToList();
        }
    }
}
