using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Weather.Application.Commands;
using Weather.Application.Interfaces;
using Weather.Domain.Entities;

namespace Weather.Application.Handlers
{
    public class CreateWeatherNoteCommandHandler : IRequestHandler<CreateWeatherNoteCommand, Guid>
    {
        private readonly IWeatherNoteRepository _repository;
        private readonly IValidator<CreateWeatherNoteCommand> _validator;


        public CreateWeatherNoteCommandHandler(IWeatherNoteRepository repository, IValidator<CreateWeatherNoteCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }


        public async Task<Guid> Handle(CreateWeatherNoteCommand request, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(request, cancellationToken);

            var note = new WeatherNote
            {
                Id = Guid.NewGuid(),
                CityName = request.CityName.Trim(),
                CountryCode = request.CountryCode.Trim().ToUpperInvariant(),
                Content = request.Content.Trim(),
                CreatedAtUtc = DateTime.UtcNow
            };
            await _repository.AddAsync(note, cancellationToken);
            return note.Id;
        }
    }
}
