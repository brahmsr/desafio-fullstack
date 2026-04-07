using FluentAssertions;
using NSubstitute;
using TemperaturaCidade.Application.Features.Weather.GetHistory;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Exceptions;

namespace TemperaturaCidade.Tests.Application
{
    [TestFixture]
    public class GetHistoryHandlerTests
    {
        private IWeatherRepository _repository = null!;
        private GetHistoryHandler _handler = null!;

        [SetUp]
        public void SetUp()
        {
            _repository = Substitute.For<IWeatherRepository>();
            _handler = new GetHistoryHandler(_repository);
        }

        [Test]
        public async Task ExecuteAsync_WithCity_ReturnsMappedDtos()
        {
            // Arrange
            var readings = new List<WeatherReading>
            {
                WeatherReading.ForCity("Salvador", 35m),
                WeatherReading.ForCity("Salvador", 33m)
            };

            _repository.GetHistoryByCityAsync("Salvador", Arg.Any<CancellationToken>())
                       .Returns(readings);

            // Act
            var result = await _handler.ExecuteAsync(new GetHistoryQuery("Salvador", null, null));

            // Assert
            result.Should().HaveCount(2);
            result.Should().AllSatisfy(r => r.City.Should().Be("Salvador"));
        }

        [Test]
        public async Task ExecuteAsync_WithCity_CallsCorrectRepositoryMethod()
        {
            // Arrange
            _repository.GetHistoryByCityAsync("Belém", Arg.Any<CancellationToken>())
                       .Returns(new List<WeatherReading>());

            // Act
            await _handler.ExecuteAsync(new GetHistoryQuery("Belém", null, null));

            // Assert
            await _repository.Received(1).GetHistoryByCityAsync("Belém", Arg.Any<CancellationToken>());
            await _repository.DidNotReceive()
                             .GetHistoryByCoordinatesAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_WithCoordinates_CallsCorrectRepositoryMethod()
        {
            // Arrange
            _repository.GetHistoryByCoordinatesAsync(-15.78, -47.93, Arg.Any<CancellationToken>())
                       .Returns(new List<WeatherReading>());

            // Act
            await _handler.ExecuteAsync(new GetHistoryQuery(null, -15.78, -47.93));

            // Assert
            await _repository.Received(1)
                             .GetHistoryByCoordinatesAsync(-15.78, -47.93, Arg.Any<CancellationToken>());
            await _repository.DidNotReceive()
                             .GetHistoryByCityAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public async Task ExecuteAsync_CityTakesPriorityOverCoordinates()
        {
            // Arrange — ambos informados: cidade tem prioridade
            _repository.GetHistoryByCityAsync("Natal", Arg.Any<CancellationToken>())
                       .Returns(new List<WeatherReading>());

            // Act
            await _handler.ExecuteAsync(new GetHistoryQuery("Natal", -5.79, -35.21));

            // Assert
            await _repository.Received(1).GetHistoryByCityAsync("Natal", Arg.Any<CancellationToken>());
            await _repository.DidNotReceive()
                             .GetHistoryByCoordinatesAsync(Arg.Any<double>(), Arg.Any<double>(), Arg.Any<CancellationToken>());
        }

        [Test]
        public void ExecuteAsync_NoParams_ThrowsDomainException()
        {
            // Act
            var act = async () => await _handler.ExecuteAsync(new GetHistoryQuery(null, null, null));

            // Assert
            act.Should().ThrowAsync<DomainException>()
               .WithMessage("*cidade*coordenadas*");
        }

        [Test]
        public void ExecuteAsync_OnlyLatitudeWithoutLongitude_ThrowsDomainException()
        {
            // Act — latitude sem longitude não é suficiente
            var act = async () => await _handler.ExecuteAsync(new GetHistoryQuery(null, -23.55, null));

            // Assert
            act.Should().ThrowAsync<DomainException>();
        }

        [Test]
        public async Task ExecuteAsync_EmptyHistory_ReturnsEmptyList()
        {
            // Arrange
            _repository.GetHistoryByCityAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
                       .Returns(new List<WeatherReading>());

            // Act
            var result = await _handler.ExecuteAsync(new GetHistoryQuery("CidadeVazia", null, null));

            // Assert
            result.Should().BeEmpty();
        }
    }
}
