using Microsoft.Extensions.Configuration;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Enums;
using TemperaturaCidade.Infrastructure.External;

namespace TemperaturaCidade.Infrastructure.Providers
{
    public class OpenWeatherProvider : IWeatherProvider
    {
        private readonly OpenWeatherClient _client;
        private readonly string _apiKey;

        public OpenWeatherProvider(OpenWeatherClient client, IConfiguration config)
        {
            _client = client;
            _apiKey = config["OpenWeatherMap:ApiKey"]
                ?? throw new InvalidOperationException("OpenWeatherMap:ApiKey não configurada.");
        }

        public async Task<WeatherData> GetByCityAsync(string city, CancellationToken ct = default)
        {
            var response = await _client.GetByCityAsync(city, _apiKey, ct);
            return new WeatherData(response.Main.Temp, TemperatureUnit.Celsius);
        }

        public async Task<WeatherData> GetByCoordinatesAsync(double latitude, double longitude, CancellationToken ct = default)
        {
            var response = await _client.GetByCoordinatesAsync(latitude, longitude, _apiKey, ct);
            return new WeatherData(response.Main.Temp, TemperatureUnit.Celsius);
        }
    }
}
