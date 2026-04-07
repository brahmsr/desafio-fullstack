using TemperaturaCidade.Application.Shared;
using TemperaturaCidade.Domain.Entities;

namespace TemperaturaCidade.Application.Interfaces
{
    public interface IWeatherRepository
    {
        Task AddAsync(WeatherReading reading, CancellationToken ct = default);
        Task<PagedResult<WeatherReading>> GetHistoryByCityAsync(string city, CancellationToken ct = default, int page = 1, int pageSize = 10);
        Task<PagedResult<WeatherReading>> GetHistoryByCoordinatesAsync(double latitude, double longitude, CancellationToken ct = default, int page=1, int pageSize=10);
        Task<PagedResult<WeatherReading>> GetAllHistoryAsync(CancellationToken ct = default, int page = 1, int pageSize = 10);
    }
}
