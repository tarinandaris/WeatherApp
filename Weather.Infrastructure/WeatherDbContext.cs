using Microsoft.EntityFrameworkCore;
using Weather.Domain.Entities;

namespace Weather.Infrastructure
{
    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options)
        {
        }

        public DbSet<Country> Countries => Set<Country>();
        public DbSet<City> Cities => Set<City>();
        public DbSet<WeatherNote> WeatherNotes => Set<WeatherNote>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Country
            modelBuilder.Entity<Country>(b =>
            {
                b.ToTable("Countries");
                b.HasKey(c => c.Code);
                b.Property(c => c.Code).HasMaxLength(2).IsRequired();
                b.Property(c => c.Name).HasMaxLength(100).IsRequired();

                b.HasData(
                    new { Code = "AU", Name = "Australia" },
                    new { Code = "ID", Name = "Indonesia" },
                    new { Code = "JP", Name = "Japan" },
                    new { Code = "GB", Name = "United Kingdom" },
                    new { Code = "US", Name = "United States" });
            });

            // City
            modelBuilder.Entity<City>(b =>
            {
                b.ToTable("Cities");
                b.HasKey(c => c.Id);
                b.Property(c => c.Id).ValueGeneratedNever();
                b.Property(c => c.Name).HasMaxLength(100).IsRequired();
                b.Property(c => c.CountryCode).HasMaxLength(2).IsRequired();

                b.HasOne<Country>()
                    .WithMany()
                    .HasForeignKey(c => c.CountryCode)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasData(
                    new { Id = 1, Name = "Sydney", CountryCode = "AU" },
                    new { Id = 2, Name = "Melbourne", CountryCode = "AU" },
                    new { Id = 3, Name = "Brisbane", CountryCode = "AU" },
                    new { Id = 4, Name = "Jakarta", CountryCode = "ID" },
                    new { Id = 5, Name = "Surabaya", CountryCode = "ID" },
                    new { Id = 6, Name = "Bandung", CountryCode = "ID" },
                    new { Id = 7, Name = "Tokyo", CountryCode = "JP" },
                    new { Id = 8, Name = "Osaka", CountryCode = "JP" },
                    new { Id = 9, Name = "London", CountryCode = "GB" },
                    new { Id = 10, Name = "Manchester", CountryCode = "GB" },
                    new { Id = 11, Name = "New York", CountryCode = "US" },
                    new { Id = 12, Name = "Seattle", CountryCode = "US" });
            });

            // WeatherNote
            modelBuilder.Entity<WeatherNote>(b =>
            {
                b.ToTable("WeatherNotes");
                b.HasKey(n => n.Id);
                b.Property(n => n.Id).ValueGeneratedNever(); // Guid is created by the domain
                b.Property(n => n.CityName).HasMaxLength(100).IsRequired();
                b.Property(n => n.CountryCode).HasMaxLength(2).IsRequired();

                // SQLite loses DateTimeKind; mark values as UTC when reading
                b.Property(n => n.CreatedAtUtc)
                    .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            });
        }
    }
}
