using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Infrastructure.Providers
{
    public class FakeWeatherProvider : IWeatherProvider
    {
        private static readonly Random _rng = new();

        public Task<WeatherData> GetByCityAsync(string city, CancellationToken ct = default)
        {
            // temperatura determinística por cidade + variação aleatória pequena
            var baseTemp = Math.Abs(city.GetHashCode() % 35) + 5; // vai retornar valores entre 5°C e 40°C
            var jitter = _rng.NextDouble() * 4 - 2;               // ±2°C para ficar "profissional"
            var temp = (decimal)Math.Round(baseTemp + jitter, 1);

            return Task.FromResult(new WeatherData(temp, TemperatureUnit.Celsius));
        }

        public Task<WeatherData> GetByCoordinatesAsync(double latitude, double longitude, CancellationToken ct = default)
        {
            // a temperatura baseada na latitude (quanto mais próximo dos polos, mais frio)
            var baseTemp = (decimal)(30 - Math.Abs(latitude) * 0.5);
            var jitter = (decimal)(_rng.NextDouble() * 4 - 2);
            var temp = Math.Round(baseTemp + jitter, 1);

            return Task.FromResult(new WeatherData(temp, TemperatureUnit.Celsius));
        }
    }
}
