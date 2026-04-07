using System.Text.Json.Serialization;

namespace TemperaturaCidadeMAUI.Models
{
    public class PagedWeatherResponse
    {
        [JsonPropertyName("items")]
        public List<ApiResponse> Items { get; set; } = [];

        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }
    }
}
