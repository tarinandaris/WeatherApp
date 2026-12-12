# CLAUDE.md

## Project
Weather API: ASP.NET Core 8 Web API with Onion Architecture + CQRS (MediatR), EF Core with SQLite,
OpenWeatherMap integration, and a Blazor WebAssembly front-end (`Weather.Client`).

## Commands
- Build: `dotnet build`
- Test: `dotnet test`
- Run API: `dotnet run --project Weather/Weather.Api.csproj` (http://localhost:5037, https://localhost:7143)
- Run client: `dotnet run --project Weather.Client/Weather.Client.csproj` (https://localhost:7146, http://localhost:5294)
- The client calls the API at `ApiBaseUrl` in `Weather.Client/wwwroot/appsettings.json` (https://localhost:7143/).
  The API allows these client origins through the CORS policy `ClientPolicy` in `Program.cs`.
- API key: set `OpenWeatherMap:ApiKey` in `Weather/appsettings.json`

## Solution layout
| Project | Layer | Contains |
|---|---|---|
| `Weather.Domain` | Domain | Entities, value objects (`Temperature`), `DomainException` |
| `Weather.Application` | Application | `Queries/`, `Commands/`, `Handlers/`, `DTOS/`, `Interfaces/` |
| `Weather.Infrastructure` | Infrastructure | `WeatherDbContext`, `Repositories/`, `Services/` (OpenWeatherMap) |
| `Weather` (Weather.Api) | Presentation | `Controllers/`, `Middleware/`, `Program.cs` (DI wiring) |
| `Weather.Client` | Front-end | Blazor WASM, `Pages/WeatherPage.razor` |
| `Weather.Test` | Tests | Domain, handler and API integration tests |

## Architecture rules
- Dependencies point inwards only: Api → Infrastructure → Application → Domain.
- Domain must not reference any NuGet package or other project.
- Application defines interfaces (`ICountryRepository`, `IWeatherService`, ...); Infrastructure implements them.
- Application must not reference EF Core, HttpClient or ASP.NET Core.
- Controllers are thin: inject `IMediator`, build the request, call `_mediator.Send(...)`, map the result to an HTTP response. No business logic.
- Register every new repository/service in `Weather/Program.cs`.

## Packages per project
- `Weather.Domain`: no packages.
- `Weather.Application`: `MediatR`, `FluentValidation.DependencyInjectionExtensions`.
- `Weather.Infrastructure`: `Microsoft.EntityFrameworkCore.Sqlite` only. Do not add `EntityFramework` (EF6) or `Microsoft.EntityFrameworkCore.InMemory` here.
- `Weather.Test`: xUnit, `Moq`, `Microsoft.EntityFrameworkCore.InMemory`, `Microsoft.AspNetCore.Mvc.Testing`.

## CQRS
- Query: `GetXxxQuery` in `Queries/` + `GetXxxQueryHandler` in `Handlers/`, returns a DTO or a `List<XxxDto>`.
- Use `List<T>`, not `IReadOnlyList<T>`, in query and handler signatures (e.g. `IRequest<List<CountryDto>>`).
- A query without parameters is a one-line class: `public class GetCountriesQuery : IRequest<List<CountryDto>> { }`.
- Command: `CreateXxxCommand` in `Commands/` + `CreateXxxCommandHandler` in `Handlers/`, returns the new ID (`Guid`).
- When a resource is not found, the handler returns `null` and the controller returns `404 NotFound()`.
- POST endpoints return `201 Created` with `{ id }`.

## Validation
- FluentValidation. The validator is a nested class in the same file as its command
  (e.g. `CreateWeatherNoteCommand.CreateWeatherNoteCommandValidator`).
- The command handler injects `IValidator<TCommand>` and calls `ValidateAndThrowAsync` before doing any work.
- No MediatR pipeline behavior. Validators are registered with `AddValidatorsFromAssembly`.

## Error handling
- `Weather/Middleware/ExceptionHandlingMiddleware.cs` converts exceptions to `ProblemDetails`:
  - `ValidationException` → 400 (`ValidationProblemDetails` with errors per field)
  - `DomainException` → 400
  - `HttpRequestException` (weather provider) → 502
  - anything else → 500 (logged)
- Do not add try/catch in controllers or handlers for these cases.

## EF Core
- Every read must use `.AsNoTracking()`.
- Writes go through a repository: `Add(...)` then `SaveChangesAsync(...)`.
- Database is created and seeded on startup with `EnsureCreated()`; seed data lives in `WeatherDbContext.OnModelCreating` (`HasData`).
- Connection string: `ConnectionStrings:WeatherDb` in `appsettings.json`.

## Weather integration
- OpenWeatherMap is only called through `IWeatherService` (`OpenWeatherMapService`, registered with `AddHttpClient`).
- Requests use `units=imperial`, so the provider returns Fahrenheit.
- Fahrenheit → Celsius conversion and dew point are done only by the `Temperature` value object in Domain
  (`Temperature.FromFahrenheit`, `.Celsius`, `.DewPoint(humidity)`). Do not convert temperatures anywhere else.
- Options: `OpenWeatherMap:BaseUrl`, `OpenWeatherMap:ApiKey` in `Weather/appsettings.json`, read by `OpenWeatherMapService` through `IOptions<OpenWeatherMapOptions>`.
  The key is kept in `appsettings.json` for simplicity (demo project). In production, use a secret manager or an environment variable instead.

## Code style
- Use plain `class`, not `record`.
- Use normal constructors that assign `private readonly _fields`, not primary constructors.
- Namespaces: both block-scoped (`namespace X { ... }`) and file-scoped (`namespace X;`) are used in the codebase; follow the style of the surrounding files.
- Entities and DTOs are simple classes with public `{ get; set; }` properties; strings default to `= string.Empty`.
- Keep files small and few; prefer one class per file (exception: a validator next to its command).

## Naming
- Query / command: `GetXxxQuery`, `CreateXxxCommand`
- Handler: `GetXxxQueryHandler`, `CreateXxxCommandHandler`
- DTO: `XxxDto` (in namespace `Weather.Application.DTOS`)
- Exceptions to the `Dto` suffix: models for external weather data are named after their source:
  `ExternalWeatherData` (Application, `DTOS/`, data returned by `IWeatherService`) and
  `OpenWeatherMapResponse` (Infrastructure, `Services/`, raw OpenWeatherMap JSON).
- Interface: `IXxx`, repository: `IXxxRepository` / `XxxRepository`
- Async method: `XxxAsync`, always taking a `CancellationToken`

## Front-end (`Weather.Client`, Blazor WebAssembly)
- `Pages/WeatherPage.razor` (`/weather`) holds the whole workflow: country dropdown → city dropdown → weather metrics → save-note form with success/error feedback.
- JSON models for API responses are plain classes inside the page's `@code` block (`CountryItem`, `CityItem`, `WeatherItem`, ...), not a shared project.
- `Pages/Home.razor` (`/`) is only a landing page with a button to `/weather`. The nav menu has a single **Weather** link.
- Use the injected `HttpClient` (base address from `ApiBaseUrl`); show API errors (`ProblemDetails`) to the user instead of throwing.

## Git
- `.gitignore` excludes `bin/`, `obj/`, `.vs/`, `*.user`, test results and `*.db` (`weather.db`). Never commit these.

## Testing (`Weather.Test`, xUnit)
- All tests run offline, with no network calls.
- Domain tests: `Temperature` conversion edge cases (freezing, boiling, negative, absolute zero) and dew point.
- Query handler tests: dependencies mocked with Moq.
- Command handler tests: real repository on EF Core In-Memory, assert the saved state.
- API tests: `WebApplicationFactory<Program>` with SQLite replaced by EF Core In-Memory and
  `IWeatherService` replaced by `FakeWeatherService`. `Program.cs` ends with `public partial class Program { }`.
