using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Application.Shared;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Exceptions;
using TemperaturaCidade.Domain.Services;

namespace TemperaturaCidade.Application.Features.Weather.GetHistory
{
    public class GetHistoryHandler
    {
        private readonly IWeatherRepository _repository;

        public GetHistoryHandler(IWeatherRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<WeatherReadingDto>> ExecuteAsync(GetHistoryQuery query, CancellationToken ct = default)
        {
            PagedResult<WeatherReading> readings;

            if (!string.IsNullOrWhiteSpace(query.City))
            {
                readings = await _repository.GetHistoryByCityAsync(query.City.Trim(), ct, query.Page, query.PageSize);
            }
            else if (query.Latitude.HasValue && query.Longitude.HasValue)
            {
                readings = await _repository.GetHistoryByCoordinatesAsync(query.Latitude.Value, query.Longitude.Value, ct, query.Page, query.PageSize);
            }
            else
            {
                // If no filters are provided, return all readings with pagination
                readings = await _repository.GetAllHistoryAsync(ct, query.Page, query.PageSize);
            }

            return new PagedResult<WeatherReadingDto>
            {
                Items = readings.Items.Select(r => ToDto(r, query.Unit)).ToList(),
                TotalCount = readings.TotalCount,
                Page = readings.Page,
                PageSize = readings.PageSize
            };
        }

        private static WeatherReadingDto ToDto(WeatherReading r, Domain.Enums.TemperatureUnit targetUnit)
        {
            var converted = TemperatureConverter.Convert(r.Temperature, targetUnit);
            return new(r.Id, r.City, r.Latitude, r.Longitude, converted, targetUnit.ToString(), r.RecordedAt);
        }
    }
}
