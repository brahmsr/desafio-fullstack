using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Application.Interfaces
{
    public record WeatherData(decimal Temperature, TemperatureUnit Unit);

    public interface IWeatherProvider
    {
        Task<WeatherData> GetByCityAsync(string city, CancellationToken ct = default);
        Task<WeatherData> GetByCoordinatesAsync(double latitude, double longitude, CancellationToken ct = default);
    }
}
