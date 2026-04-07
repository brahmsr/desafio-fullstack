using FluentAssertions;
using TemperaturaCidade.Domain.Exceptions;
using TemperaturaCidade.Domain.ValueObjects;

namespace TemperaturaCidade.Tests.Domain
{
    [TestFixture]
    public class CoordinatesTests
    {
        [Test]
        public void Constructor_ValidValues_CreatesCoordinates()
        {
            // Arrange & Act
            var coords = new Coordinates(-23.55, -46.63);

            // Assert
            coords.Latitude.Should().Be(-23.55);
            coords.Longitude.Should().Be(-46.63);
        }

        [TestCase(-91.0)]
        [TestCase(91.0)]
        [TestCase(double.MinValue)]
        [TestCase(double.MaxValue)]
        public void Constructor_InvalidLatitude_ThrowsDomainException(double latitude)
        {
            // Act
            var act = () => new Coordinates(latitude, 0);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("*Latitude*");
        }

        [TestCase(-181.0)]
        [TestCase(181.0)]
        public void Constructor_InvalidLongitude_ThrowsDomainException(double longitude)
        {
            // Act
            var act = () => new Coordinates(0, longitude);

            // Assert
            act.Should().Throw<DomainException>()
               .WithMessage("*Longitude*");
        }

        [TestCase(-90.0, -180.0)]
        [TestCase(90.0, 180.0)]
        [TestCase(0.0, 0.0)]
        public void Constructor_BoundaryValues_DoesNotThrow(double lat, double lon)
        {
            // Act
            var act = () => new Coordinates(lat, lon);

            // Assert
            act.Should().NotThrow();
        }

        [Test]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var coords = new Coordinates(10.5, 20.5);

            // Assert
            coords.ToString().Should().Be("10.5,20.5");
        }

        [Test]
        public void Equality_SameValues_AreEqual()
        {
            // Arrange
            var a = new Coordinates(10.0, 20.0);
            var b = new Coordinates(10.0, 20.0);

            // Assert — record garante igualdade por valor
            a.Should().Be(b);
        }

        [Test]
        public void Equality_DifferentValues_AreNotEqual()
        {
            // Arrange
            var a = new Coordinates(10.0, 20.0);
            var b = new Coordinates(11.0, 20.0);

            // Assert
            a.Should().NotBe(b);
        }
    }
}
