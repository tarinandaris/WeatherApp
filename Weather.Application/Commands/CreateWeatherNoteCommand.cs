using FluentValidation;
using MediatR;

namespace Weather.Application.Commands;

public class CreateWeatherNoteCommand : IRequest<Guid>
{
    public string CityName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public class CreateWeatherNoteCommandValidator : AbstractValidator<CreateWeatherNoteCommand>
    {
        public CreateWeatherNoteCommandValidator()
        {
            RuleFor(x => x.CityName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.CountryCode).NotEmpty().Length(2);
            RuleFor(x => x.Content).NotEmpty().MaximumLength(500);
        }
    }
}
