using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace TemperaturaCidade.Infrastructure.External
{
    public class OpenWeatherClient
    {
        private readonly HttpClient _http;

        public OpenWeatherClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<OpenWeatherResponse> GetByCityAsync(string city, string apiKey, CancellationToken ct = default)
        {
            var url = $"weather?q={Uri.EscapeDataString(city)}&appid={apiKey}&units=metric";
            var response = await _http.GetFromJsonAsync<OpenWeatherResponse>(url, ct);
            return response ?? throw new InvalidOperationException("Resposta inválida da API OpenWeatherMap.");
        }

        public async Task<OpenWeatherResponse> GetByCoordinatesAsync(double lat, double lon, string apiKey, CancellationToken ct = default)
        {
            var url = $"weather?lat={lat}&lon={lon}&appid={apiKey}&units=metric";
            var response = await _http.GetFromJsonAsync<OpenWeatherResponse>(url, ct);
            return response ?? throw new InvalidOperationException("Resposta inválida da API OpenWeatherMap.");
        }
    }

    public record OpenWeatherResponse(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("main")] OpenWeatherMain Main
    );

    public record OpenWeatherMain(
        [property: JsonPropertyName("temp")] decimal Temp
    );
}
