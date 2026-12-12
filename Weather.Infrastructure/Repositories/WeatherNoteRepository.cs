using Weather.Application.Interfaces;
using Weather.Domain.Entities;

namespace Weather.Infrastructure.Repositories
{
    public class WeatherNoteRepository: IWeatherNoteRepository
    {
        private readonly WeatherDbContext _context;

        public WeatherNoteRepository(WeatherDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(WeatherNote note, CancellationToken cancellationToken)
        {
            _context.WeatherNotes.Add(note);                    // state: Added
            await _context.SaveChangesAsync(cancellationToken); // INSERT to database
        }
    }
}
