using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Application.Features.Weather.RegisterByCoordinates
{
    public record RegisterByCoordinatesCommand(double Latitude, double Longitude, Guid? UserId = null, TemperatureUnit Unit = TemperatureUnit.Celsius);
}
