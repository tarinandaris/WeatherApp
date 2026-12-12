using Weather.Domain.Common;
using Weather.Domain.ValueObjects;

namespace Weather.Test
{
    public class TemperatureTests
    {
        [Theory]
        [InlineData(32, 0)]          // titik beku air
        [InlineData(212, 100)]       // titik didih air
        [InlineData(-40, -40)]       // F dan C sama di -40
        [InlineData(0, -17.78)]      // negatif di Celsius
        [InlineData(-459.67, -273.15)] // nol mutlak
        [InlineData(98.6, 37)]       // suhu tubuh
        public void Celsius_IsConvertedCorrectly(double fahrenheit, double expectedCelsius)
        {
            var temperature = Temperature.FromFahrenheit(fahrenheit);

            Assert.Equal(expectedCelsius, temperature.Celsius, 2);
        }

        [Fact]
        public void FromFahrenheit_BelowAbsoluteZero_Throws()
        {
            Assert.Throws<DomainException>(() => Temperature.FromFahrenheit(-500));
        }

        [Theory]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void FromFahrenheit_InvalidNumber_Throws(double fahrenheit)
        {
            Assert.Throws<DomainException>(() => Temperature.FromFahrenheit(fahrenheit));
        }

        [Fact]
        public void DewPoint_At100PercentHumidity_EqualsTemperature()
        {
            var temperature = Temperature.FromFahrenheit(77); // 25 °C

            var dewPoint = temperature.DewPoint(100);

            Assert.Equal(25, dewPoint.Celsius, 1);
        }

        [Fact]
        public void DewPoint_At50PercentHumidity_IsAbout14C()
        {
            var temperature = Temperature.FromFahrenheit(77); // 25 °C

            var dewPoint = temperature.DewPoint(50);

            Assert.Equal(13.9, dewPoint.Celsius, 1);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(101)]
        public void DewPoint_InvalidHumidity_Throws(int humidity)
        {
            var temperature = Temperature.FromFahrenheit(77);

            Assert.Throws<DomainException>(() => temperature.DewPoint(humidity));
        }
    }
}
