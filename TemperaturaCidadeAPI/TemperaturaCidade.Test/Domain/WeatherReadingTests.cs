using FluentAssertions;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Tests.Domain
{
    [TestFixture]
    public class WeatherReadingTests
    {
        // ── ForCity ────────────────────────────────────────────────────────────

        [Test]
        public void ForCity_ValidCity_ReturnsReadingWithCorrectValues()
        {
            // Act
            var reading = WeatherReading.ForCity("São Paulo", 28.5m);

            // Assert
            reading.City.Should().Be("São Paulo");
            reading.Temperature.Should().Be(28.5m);
            reading.Unit.Should().Be(TemperatureUnit.Celsius);
            reading.Latitude.Should().BeNull();
            reading.Longitude.Should().BeNull();
            reading.Id.Should().NotBeEmpty();
            reading.RecordedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        }

        [TestCase("")]
        [TestCase("   ")]
        public void ForCity_EmptyOrWhitespaceCity_ThrowsArgumentException(string city)
        {
            // Act
            var act = () => WeatherReading.ForCity(city, 20m);

            // Assert
            act.Should().Throw<ArgumentException>()
               .WithParameterName("city");
        }

        [Test]
        public void ForCity_CityWithExtraWhitespace_TrimsValue()
        {
            // Act
            var reading = WeatherReading.ForCity("  Curitiba  ", 15m);

            // Assert
            reading.City.Should().Be("Curitiba");
        }

        [Test]
        public void ForCity_WithExplicitUnit_SetsCorrectUnit()
        {
            // Act
            var reading = WeatherReading.ForCity("London", 59m, TemperatureUnit.Fahrenheit);

            // Assert
            reading.Unit.Should().Be(TemperatureUnit.Fahrenheit);
        }

        // ── ForCoordinates ─────────────────────────────────────────────────────

        [Test]
        public void ForCoordinates_ValidValues_ReturnsReadingWithCorrectValues()
        {
            // Act
            var reading = WeatherReading.ForCoordinates(-23.55, -46.63, 28m);

            // Assert
            reading.Latitude.Should().Be(-23.55);
            reading.Longitude.Should().Be(-46.63);
            reading.Temperature.Should().Be(28m);
            reading.Unit.Should().Be(TemperatureUnit.Celsius);
            reading.City.Should().BeNull();
            reading.Id.Should().NotBeEmpty();
        }

        [Test]
        public void ForCoordinates_EachCallGeneratesUniqueId()
        {
            // Act
            var r1 = WeatherReading.ForCity("Brasília", 30m);
            var r2 = WeatherReading.ForCity("Brasília", 30m);

            // Assert
            r1.Id.Should().NotBe(r2.Id);
        }
    }
}
