using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Weather.Domain.Common;

namespace Weather.Api.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException ex)
            {
                var errors = ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

                await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Validation failed", new ValidationProblemDetails(errors));
            }
            catch (DomainException ex)
            {
                await WriteProblemAsync(context, StatusCodes.Status400BadRequest, ex.Message, new ProblemDetails());
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Weather provider call failed");
                await WriteProblemAsync(context, StatusCodes.Status502BadGateway, "Weather provider is unavailable", new ProblemDetails());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception");
                await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, "An unexpected error occurred", new ProblemDetails());
            }
        }

        private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title, ProblemDetails problem)
        {
            problem.Status = statusCode;
            problem.Title = title;
            problem.Instance = context.Request.Path;

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, contentType: "application/problem+json");
        }
    }
}
