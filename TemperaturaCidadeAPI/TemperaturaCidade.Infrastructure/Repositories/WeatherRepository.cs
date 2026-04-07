using Microsoft.EntityFrameworkCore;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Application.Shared;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Infrastructure.Persistence;

namespace TemperaturaCidade.Infrastructure.Repositories
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly AppDbContext _db;
        private const double CoordinateTolerance = 0.01; // ~1km

        public WeatherRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(WeatherReading reading, CancellationToken ct = default)
        {
            _db.WeatherReadings.Add(reading);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<PagedResult<WeatherReading>> GetHistoryByCityAsync(string city, CancellationToken ct = default, int page = 1, int pageSize = 10)
        {
            var cutoff = DateTime.UtcNow.AddDays(-30);
            page = page < 1 ? 1 : page;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var query = _db.WeatherReadings
                        .AsNoTracking()
                        .Where(r => r.City != null
                            && EF.Functions.ILike(r.City, $"%{city}%")
                            && r.RecordedAt >= cutoff);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                        .OrderByDescending(r => r.RecordedAt)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync(ct);

            return new PagedResult<WeatherReading>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<WeatherReading>> GetHistoryByCoordinatesAsync(
            double latitude, double longitude, CancellationToken ct = default, int page = 1, int pageSize = 10)
        {
            var cutoff = DateTime.UtcNow.AddDays(-30);
            page = page < 1 ? 1 : page;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var query = _db.WeatherReadings
                        .AsNoTracking()
                        .Where(r => r.Latitude.HasValue
                            && r.Longitude.HasValue
                            && Math.Abs(r.Latitude.Value - latitude) <= CoordinateTolerance
                            && Math.Abs(r.Longitude.Value - longitude) <= CoordinateTolerance
                            && r.RecordedAt >= cutoff);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                        .OrderByDescending(r => r.RecordedAt)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync(ct);

            return new PagedResult<WeatherReading>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<WeatherReading>> GetAllHistoryAsync(
            CancellationToken ct = default, int page = 1, int pageSize = 10)
        {
            var cutoff = DateTime.UtcNow.AddDays(-30);
            page = page < 1 ? 1 : page;
            pageSize = pageSize <= 0 ? 10 : pageSize;

            var query = _db.WeatherReadings
                        .AsNoTracking()
                        .Where(r => r.RecordedAt >= cutoff);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                        .OrderByDescending(r => r.RecordedAt)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToListAsync(ct);

            return new PagedResult<WeatherReading>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
