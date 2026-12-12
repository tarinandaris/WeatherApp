using MediatR;
using Microsoft.AspNetCore.Mvc;
using Weather.Application.Queries;

namespace Weather.Api.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CountriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCountriesQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{countryCode}/cities")]
        public async Task<IActionResult> GetCities(string countryCode, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCitiesByCountryQuery { CountryCode = countryCode }, cancellationToken);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }
    }
}
