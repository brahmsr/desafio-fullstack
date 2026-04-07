using FluentAssertions;
using NSubstitute;
using TemperaturaCidade.Application.Features.Weather.RegisterByCoordinates;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Enums;
using TemperaturaCidade.Domain.Exceptions;

namespace TemperaturaCidade.Tests.Application
{
    [TestFixture]
    public class RegisterByCoordinatesHandlerTests
    {
        private IWeatherProvider _provider = null!;
        private IWeatherRepository _repository = null!;
        private RegisterByCoordinatesHandler _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _provider = Substitute.For<IWeatherProvider>();
            _repository = Substitute.For<IWeatherRepository>();
            _handler = new RegisterByCoordinatesHandler(_provider, _repository);
        }

        [Test]
        public async Task ExecuteAsync_ValidCoordinates_ReturnsDto()
        {
            // Arrange
            _provider.GetByCoordinatesAsync(-23.55, -46.63, Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(29m, TemperatureUnit.Celsius));

            // Act
            var result = await _handler.ExecuteAsync(
                new RegisterByCoordinatesCommand(-23.55, -46.63));

            // Assert
            result.Latitude.Should().Be(-23.55);
            result.Longitude.Should().Be(-46.63);
            result.Temperature.Should().Be(29m);
            result.Unit.Should().Be("Celsius");
        }

        [Test]
        public async Task ExecuteAsync_ValidCoordinates_PersistsReading()
        {
            // Arrange
            _provider.GetByCoordinatesAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>())
                     .Returns(new WeatherData(18m, TemperatureUnit.Celsius));

            // Act
            await _handler.ExecuteAsync(new RegisterByCoordinatesCommand(10.0, 20.0));

            // Assert
            await _repository.Received(1).AddAsync(
                Arg.Any<TemperaturaCidade.Domain.Entities.WeatherReading>(),
                Arg.Any<CancellationToken>());
        }

        [TestCase(91.0, 0.0)]
        [TestCase(-91.0, 0.0)]
        [TestCase(0.0, 181.0)]
        [TestCase(0.0, -181.0)]
        public void ExecuteAsync_InvalidCoordinates_ThrowsDomainException(double lat, double lon)
        {
            // Act — o Coordinates VO valida antes de chamar o provider
            var act = async () => await _handler.ExecuteAsync(
                new RegisterByCoordinatesCommand(lat, lon));

            // Assert
            act.Should().ThrowAsync<DomainException>();
        }

        [Test]
        public async Task ExecuteAsync_InvalidCoordinates_DoesNotCallProvider()
        {
            // Act
            try { await _handler.ExecuteAsync(new RegisterByCoordinatesCommand(999, 999)); }
            catch (DomainException) { /* esperado */ }

            // Assert
            await _provider.DidNotReceive()
                           .GetByCoordinatesAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>());
        }
    }
}
