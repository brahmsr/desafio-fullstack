using FluentAssertions;
using TemperaturaCidade.Domain.Enums;
using TemperaturaCidade.Infrastructure.Providers;

namespace TemperaturaCidade.Tests.Infrastructure
{
    [TestFixture]
    public class FakeWeatherProviderTests
    {
        private FakeWeatherProvider _provider = null!;

        [SetUp]
        public void SetUp()
        {
            _provider = new FakeWeatherProvider();
        }

        [Test]
        public async Task GetByCityAsync_ReturnsWeatherDataInCelsius()
        {
            // Act
            var result = await _provider.GetByCityAsync("São Paulo");

            // Assert
            result.Should().NotBeNull();
            result.Unit.Should().Be(TemperatureUnit.Celsius);
        }

        [Test]
        public async Task GetByCityAsync_TemperatureInExpectedRange()
        {
            // Act
            var result = await _provider.GetByCityAsync("Rio de Janeiro");

            // Assert — base 5–40°C ± 2°C de jitter
            result.Temperature.Should().BeInRange(3m, 42m);
        }

        [Test]
        public async Task GetByCityAsync_SameCityReturnsSimilarTemperature()
        {
            // Arrange — a base é determinística (hash da cidade), apenas o jitter varia
            var results = new List<decimal>();
            for (int i = 0; i < 10; i++)
                results.Add((await _provider.GetByCityAsync("Curitiba")).Temperature);

            // Assert — variação máxima de ±4°C (2x o jitter máximo)
            var spread = results.Max() - results.Min();
            spread.Should().BeLessOrEqualTo(4m);
        }

        [Test]
        public async Task GetByCoordinatesAsync_ReturnsWeatherDataInCelsius()
        {
            // Act
            var result = await _provider.GetByCoordinatesAsync(-23.55, -46.63);

            // Assert
            result.Should().NotBeNull();
            result.Unit.Should().Be(TemperatureUnit.Celsius);
        }

        [Test]
        public async Task GetByCoordinatesAsync_EquatorWarmerThanPoles()
        {
            // Arrange & Act
            var equator = await _provider.GetByCoordinatesAsync(0, 0);
            var pole = await _provider.GetByCoordinatesAsync(89, 0);

            // Assert — latitude 0 deve ser mais quente que latitude 89
            equator.Temperature.Should().BeGreaterThan(pole.Temperature);
        }
    }
}
