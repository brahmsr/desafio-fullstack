using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TemperaturaCidadeMAUI.Models;

namespace TemperaturaCidadeMAUI.Services
{
    public class WeatherService
    {
        private readonly HttpClient _http;
        private readonly AuthService _auth;

        public WeatherService(AuthService auth)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000")
            };
            _auth = auth;
        }

        /// <summary>
        /// Adiciona o header para obter os dados da api
        /// </summary>
        private async Task AddAuthHeader()
        {
            var token = await _auth.GetToken();

            if (token != null)
            {
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        /// <summary>
        ///  Busca a temperatura por cidade
        /// </summary>
        /// <param name="city"></param>
        /// <returns></returns>
        public async Task<ApiResponse?> GetByCityAsync(string city, string unit)
        {
            await AddAuthHeader();
            try
            {
                var response = await _http.PostAsJsonAsync($"/api/weather/city?unit={unit}", new { City = city });
                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro HTTP {(int)response.StatusCode} ao buscar por cidade.");
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<ApiResponse>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar temperatura por cidade: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Busca a temperatura por coordenadas geográficas (latitude e longitude)
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <returns></returns>
        public async Task<ApiResponse?> GetByCoordinatesAsync(double latitude, double longitude, string unit)
        {
            await AddAuthHeader();
            try
            {
                var response = await _http.PostAsJsonAsync($"/api/weather/coordinates?unit={unit}", new { Latitude = latitude, Longitude = longitude });
                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro HTTP {(int)response.StatusCode} ao buscar por coordenadas.");
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<ApiResponse>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar temperatura por coordenadas: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Busca o histórico de temperaturas de forma paginada
        /// </summary>
        /// <param name="city">Nome da cidade (opcional)</param>
        /// <param name="latitude">Latitude (opcional)</param>
        /// <param name="longitude">Longitude (opcional)</param>
        /// <param name="unit">Unidade de temperatura</param>
        /// <param name="page">Página da pesquisa</param>
        /// <param name="pageSize">Quantidade de itens por página</param>
        /// <returns></returns>
        public async Task<PagedWeatherResponse?> GetHistoryAsync(
            string? city = null,
            double? latitude = null,
            double? longitude = null,
            int unit = 0,
            int page = 1,
            int pageSize = 10)
        {
            await AddAuthHeader();
            try
            {
                var queryParams = new List<string> { $"unit={unit}", $"page={page}", $"pageSize={pageSize}" };

                if (!string.IsNullOrWhiteSpace(city))
                    queryParams.Add($"city={Uri.EscapeDataString(city)}");

                if (latitude.HasValue)
                    queryParams.Add($"latitude={latitude.Value:F6}");

                if (longitude.HasValue)
                    queryParams.Add($"longitude={longitude.Value:F6}");

                var query = string.Join("&", queryParams);
                var url = $"/api/weather/history?{query}";

                var response = await _http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro HTTP {(int)response.StatusCode} ao buscar histórico.");
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<PagedWeatherResponse>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao buscar histórico: {ex.Message}");
                return null;
            }
        }
    }
}
