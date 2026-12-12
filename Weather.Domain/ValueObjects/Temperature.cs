using Weather.Domain.Common;

namespace Weather.Domain.ValueObjects
{
    public class Temperature
    {
        public const double AbsoluteZeroFahrenheit = -459.67;

        private Temperature(double fahrenheit)
        {
            Fahrenheit = fahrenheit;
        }

        public double Fahrenheit { get; }

        public double Celsius => (Fahrenheit - 32) * 5 / 9;

        public static Temperature FromFahrenheit(double fahrenheit)
        {
            if (double.IsNaN(fahrenheit) || double.IsInfinity(fahrenheit))
            {
                throw new DomainException("Temperature must be a valid number.");
            }

            if (fahrenheit < AbsoluteZeroFahrenheit)
            {
                throw new DomainException(
                    $"Temperature {fahrenheit}°F is below absolute zero ({AbsoluteZeroFahrenheit}°F).");
            }

            return new Temperature(fahrenheit);
        }

        public Temperature DewPoint(int relativeHumidity)
        {
            if (relativeHumidity <= 0 || relativeHumidity > 100)
            {
                throw new DomainException("Relative humidity must be between 1 and 100.");
            }

            const double a = 17.62;
            const double b = 243.12;
            double gamma = Math.Log(relativeHumidity / 100.0) + (a * Celsius) / (b + Celsius);
            double dewPointCelsius = (b * gamma) / (a - gamma);

            return FromFahrenheit(dewPointCelsius * 9 / 5 + 32);
        }

    }
}