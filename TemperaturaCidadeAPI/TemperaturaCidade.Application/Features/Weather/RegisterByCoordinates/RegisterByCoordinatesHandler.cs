using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Services;
using TemperaturaCidade.Domain.ValueObjects;

namespace TemperaturaCidade.Application.Features.Weather.RegisterByCoordinates
{
    public class RegisterByCoordinatesHandler
    {
        private readonly IWeatherProvider _provider;
        private readonly IWeatherRepository _repository;

        public RegisterByCoordinatesHandler(IWeatherProvider provider, IWeatherRepository repository)
        {
            _provider = provider;
            _repository = repository;
        }

        public async Task<WeatherReadingDto> ExecuteAsync(RegisterByCoordinatesCommand command, CancellationToken ct = default)
        {
            // Coordinates Value Object valida lat/lon antes de chamar o provider
            var coords = new Coordinates(command.Latitude, command.Longitude);

            var data = await _provider.GetByCoordinatesAsync(coords.Latitude, coords.Longitude, ct);

            var convertedTemp = TemperatureConverter.Convert(data.Temperature, command.Unit);

            var reading = WeatherReading.ForCoordinates(coords.Latitude, coords.Longitude, convertedTemp, command.Unit, command.UserId);

            await _repository.AddAsync(reading, ct);

            return ToDto(reading);
        }

        private static WeatherReadingDto ToDto(WeatherReading r)
        {
            return new(r.Id, r.City, r.Latitude, r.Longitude, r.Temperature, r.Unit.ToString(), r.RecordedAt);
        }
    }
}
