using FluentAssertions;
using NSubstitute;
using TemperaturaCidade.Application.Features.Weather.RegisterByCity;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Tests.Application
{
    [TestFixture]
    public class RegisterByCityHandlerTests
    {
        private IWeatherProvider _provider = null!;
        private IWeatherRepository _repository = null!;
        private RegisterByCityHandler _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _provider = Substitute.For<IWeatherProvider>();
            _repository = Substitute.For<IWeatherRepository>();
            _handler = new RegisterByCityHandler(_provider, _repository);
        }

        [Test]
        public async Task ExecuteAsync_ValidCity_ReturnsDto()
        {
            // Arrange
            _provider.GetByCityAsync("Recife", Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(31.5m, TemperatureUnit.Celsius));

            // Act
            var result = await _handler.ExecuteAsync(new RegisterByCityCommand("Recife"));

            // Assert
            result.City.Should().Be("Recife");
            result.Temperature.Should().Be(31.5m);
            result.Unit.Should().Be("Celsius");
            result.Id.Should().NotBeEmpty();
        }

        [Test]
        public async Task ExecuteAsync_ValidCity_CallsProviderOnce()
        {
            // Arrange
            _provider.GetByCityAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(25m, TemperatureUnit.Celsius));

            // Act
            await _handler.ExecuteAsync(new RegisterByCityCommand("Manaus"));

            // Assert
            await _provider.Received(1).GetByCityAsync("Manaus", Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_ValidCity_PersistsReadingToRepository()
        {
            // Arrange
            _provider.GetByCityAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(22m, TemperatureUnit.Celsius));

            // Act
            await _handler.ExecuteAsync(new RegisterByCityCommand("Fortaleza"));

            // Assert
            await _repository.Received(1).AddAsync(
                Arg.Is<TemperaturaCidade.Domain.Entities.WeatherReading>(r => r.City == "Fortaleza"),
                Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_RecordedAt_IsRecentUtcTimestamp()
        {
            // Arrange
            _provider.GetByCityAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(20m, TemperatureUnit.Celsius));

            // Act
            var result = await _handler.ExecuteAsync(new RegisterByCityCommand("Porto Alegre"));

            // Assert
            result.RecordedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(2));
        }
    }
}
