namespace TemperaturaCidade.Application.DTOs
{
    public record WeatherReadingDto(
        Guid Id,
        string? City,
        double? Latitude,
        double? Longitude,
        decimal Temperature,
        string Unit,
        DateTime RecordedAt
    );
}
