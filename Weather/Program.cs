using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Weather.Api.Middleware;
using Weather.Application.Interfaces;
using Weather.Application.Queries;
using Weather.Infrastructure;
using Weather.Infrastructure.Repositories;
using Weather.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// NEW: database + repositories
builder.Services.AddDbContext<WeatherDbContext>(options => options.UseSqlite(builder.Configuration.GetConnectionString("WeatherDb")));

builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<IWeatherNoteRepository, WeatherNoteRepository>();

builder.Services.Configure<OpenWeatherMapOptions>(builder.Configuration.GetSection(OpenWeatherMapOptions.SectionName));
builder.Services.AddHttpClient<IWeatherService, OpenWeatherMapService>((sp, client) =>
{
    var options = sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<OpenWeatherMapOptions>>().Value;
    client.BaseAddress = new Uri(options.BaseUrl);
});

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetCountriesQuery).Assembly));
builder.Services.AddValidatorsFromAssembly(typeof(GetCountriesQuery).Assembly);

builder.Services.AddCors(options =>
{
    options.AddPolicy("ClientPolicy", policy => policy.WithOrigins("http://localhost:5294", "https://localhost:7146").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// NEW: create the database and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WeatherDbContext>();
    db.Database.EnsureCreated();
}


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("ClientPolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
