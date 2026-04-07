using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Application.Features.Weather.GetHistory
{
    public record GetHistoryQuery(string? City, double? Latitude, double? Longitude, int Page = 1, int PageSize = 10, TemperatureUnit Unit = TemperatureUnit.Celsius);
}
