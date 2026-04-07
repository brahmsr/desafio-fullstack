using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Application.Features.Weather.RegisterByCity
{
    public record RegisterByCityCommand(string City, Guid? UserId = null, TemperatureUnit Unit = TemperatureUnit.Celsius);
}
