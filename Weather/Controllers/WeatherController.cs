using MediatR;
using Microsoft.AspNetCore.Mvc;
using Weather.Application.Commands;
using Weather.Application.Queries;

namespace Weather.Api.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly IMediator _mediator;

    public WeatherController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{cityName}")]
    public async Task<IActionResult> Get(string cityName, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWeatherQuery { CityName = cityName }, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("notes")]
    public async Task<IActionResult> CreateNote([FromBody] CreateWeatherNoteCommand command, CancellationToken cancellationToken)
    {
        var id = await _mediator.Send(command, cancellationToken);
        return Created($"/api/weather/notes/{id}", new { id });
    }
}
