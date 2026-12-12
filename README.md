# Weather App

## Overview

Users pick a country, then a city, see the current weather (from OpenWeatherMap), and can save a note for that city.

---

## 1. Architecture

### Onion Architecture

Onion Architecture organizes code into layers. The core business rules sit in the center, while technical details like the database and the API sit in the outer layers. In other words, outer layers can depend on inner layers, but inner layers must not depend on outer layers.

Layers, from inner to outer:

| # | Project | Layer | Description |
|---|---|---|---|
| A | `Weather.Domain` | Domain | Entities (`Country`, `City`, `WeatherNote`), the `Temperature` value object (Fahrenheit → Celsius, dew point), and `DomainException`. No NuGet packages and no project references. |
| B | `Weather.Application` | Application | CQRS requests (queries and commands), handlers, DTOs, and the interfaces that the outer layers implement. |
| C | `Weather.Infrastructure` | Infrastructure | `WeatherDbContext` (EF Core + SQLite), repository implementations, and `OpenWeatherMapService` (implements `IWeatherService`). |
| D | `Weather.Api` | Presentation | Thin controllers, `ExceptionHandlingMiddleware`, and dependency injection in `Program.cs`. |
| E | `Weather.Client` | Front-end | Blazor WebAssembly page `Pages/WeatherPage.razor`. |
| F | `Weather.Test` | Tests | xUnit, Moq, EF Core In-Memory, `WebApplicationFactory`. |

`Weather.Application` must not depend on EF Core, HttpClient or ASP.NET Core. 
The Application layer defines **what** it needs through interfaces.
The Infrastructure layer decides **how** to get the data, for example by querying a database or calling the OpenWeatherMap API.

> **Note:** Because the Application layer only knows interfaces, the database and the weather provider can be swapped (SQLite → In-Memory, OpenWeatherMap → fake service) without touching business logic. The tests rely on exactly that.

### CQRS with MediatR

Reads and writes are separate requests, and each request has its own handler:

| Endpoint | Request | Handler | Result |
|---|---|---|---|
| `GET /api/countries` | `GetCountriesQuery` | `GetCountriesQueryHandler` | `List<CountryDto>` |
| `GET /api/countries/{countryCode}/cities` | `GetCitiesByCountryQuery` | `GetCitiesByCountryQueryHandler` | `List<CityDto>` or 404 |
| `GET /api/weather/{cityName}` | `GetWeatherQuery` | `GetWeatherQueryHandler` | `WeatherDto` or 404 |
| `POST /api/weather/notes` | `CreateWeatherNoteCommand` | `CreateWeatherNoteCommandHandler` | `201 Created` with `{ id }` |

**Request flow:**

```
HTTP request → Controller → IMediator.Send(query/command) → Handler → Repository / IWeatherService → DTO → HTTP response
```

---

## 2. Setup, build and run

### Prerequisites

- .NET 8 SDK
- A free OpenWeatherMap API key from https://openweathermap.org/api. A new key can take 1–2 hours to activate.

### API key

The key is stored in `appsettings.json` in the `Weather.Api` project (`OpenWeatherMap:ApiKey`), and `OpenWeatherMapService` reads it from configuration. 
It is kept there only for simplicity. In production you would use a secret manager or an environment variable.

### Build

```bash
dotnet build
```

### Run

In Visual Studio, go to **Solution → Configure Startup Projects → Multiple startup projects** and set both `Weather.Api` and `Weather.Client` to **Start**.

- The client reads the API address from `Weather.Client/wwwroot/appsettings.json` (`ApiBaseUrl`).
- The API allows the client origins through the CORS policy `ClientPolicy` in `Program.cs`.
- On first start, the API creates `weather.db` and seeds 5 countries and 12 cities.

### Using the app

1. Choose a **country**. The city list loads.
2. Choose a **city**. The current weather is shown.
3. Type a note and click **Save note**. You'll see a green message with the new id, or a red message with the validation errors.

---

## 3. Running the tests

In Visual Studio, right-click the `Weather.Test` project and choose **Run Tests**. All tests should pass.

From the command line:

```bash
dotnet test
```

---

## 4. EF Core configuration and key decisions

- Database: The app uses SQLite (Data Source=weather.db). Tests use an in-memory database.
- Tables and sample data: WeatherDbContext.OnModelCreating defines the keys, required fields, field lengths, and the relationship between cities and countries. Deleting a country won’t delete its cities. HasData adds sample data.
- Creating the database: The app uses Database.EnsureCreated() at startup, so the demo needs no setup steps.
- Reading data: Queries use .AsNoTracking() because read-only data doesn’t need to be tracked. This uses less memory and can be faster.
- Repository interfaces: Handlers use interfaces from the Application layer. This makes them easier to test with Moq.
- Validation: Each command’s validator is kept next to that command instead of using a MediatR pipeline behavior. This keeps the setup simple and the command logic easy to follow.

---

## 5. AI assistant instructions file (`CLAUDE.md`)

`CLAUDE.md` in the solution root is the project-level instruction file for the AI coding assistant (Claude Code). The assistant reads it automatically at the start of every session, so its suggestions follow the conventions of this codebase. It defines:

- build, run and test commands;
- the solution layout and the layer boundary rules of the Onion Architecture;
- the CQRS patterns: query and command structure, the null → 404 rule, and where validation runs;
- error handling, EF Core rules (`AsNoTracking` on every read) and the weather/temperature rules;
- code style and naming conventions (`GetXxxQuery`, `CreateXxxCommand`, `XxxQueryHandler`, `IXxxRepository`, `XxxDto`, `XxxAsync`);
- the testing rules: offline only, Moq, EF Core In-Memory and `WebApplicationFactory`.

I updated `CLAUDE.md` whenever I changed the conventions, so it is always up to date. The assistant follows the rules in `CLAUDE.md`, even when they differ from its default behavior.
