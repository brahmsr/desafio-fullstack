using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Domain.Entities;
using TemperaturaCidade.Domain.Services;

namespace TemperaturaCidade.Application.Features.Weather.RegisterByCity
{
    public class RegisterByCityHandler
    {
        private readonly IWeatherProvider _provider;
        private readonly IWeatherRepository _repository;

        public RegisterByCityHandler(IWeatherProvider provider, IWeatherRepository repository)
        {
            _provider = provider;
            _repository = repository;
        }

        public async Task<WeatherReadingDto> ExecuteAsync(RegisterByCityCommand command, CancellationToken ct = default)
        {
            var data = await _provider.GetByCityAsync(command.City, ct);

            var convertedTemp = TemperatureConverter.Convert(data.Temperature, command.Unit);

            var reading = WeatherReading.ForCity(command.City, convertedTemp, command.Unit, command.UserId);

            await _repository.AddAsync(reading, ct);

            return ToDto(reading);
        }

        private static WeatherReadingDto ToDto(WeatherReading r)
        {
            return new(r.Id, r.City, r.Latitude, r.Longitude, r.Temperature, r.Unit.ToString(), r.RecordedAt);
        }
    }
}
