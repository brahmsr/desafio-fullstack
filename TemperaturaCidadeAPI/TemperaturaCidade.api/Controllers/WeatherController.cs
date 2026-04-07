using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TemperaturaCidade.Application.DTOs;
using TemperaturaCidade.Application.Features.Weather.GetHistory;
using TemperaturaCidade.Application.Features.Weather.RegisterByCity;
using TemperaturaCidade.Application.Features.Weather.RegisterByCoordinates;
using TemperaturaCidade.Application.Shared;
using TemperaturaCidade.Domain.Enums;
using TemperaturaCidade.Domain.Exceptions;

namespace TemperaturaCidade.api.Controllers
{
    [ApiController]
    [Route("api/weather")]
    [Produces("application/json")]
    [Authorize]
    public class WeatherController : ControllerBase
    {
        private readonly RegisterByCityHandler _registerByCity;
        private readonly RegisterByCoordinatesHandler _registerByCoordinates;
        private readonly GetHistoryHandler _getHistory;

        public WeatherController(
            RegisterByCityHandler registerByCity,
            RegisterByCoordinatesHandler registerByCoordinates,
            GetHistoryHandler getHistory)
        {
            _registerByCity = registerByCity;
            _registerByCoordinates = registerByCoordinates;
            _getHistory = getHistory;
        }

        /// <summary>Registra a temperatura atual de uma cidade.</summary>
        [HttpPost("city")]
        [ProducesResponseType(typeof(WeatherReadingDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WeatherReadingDto>> RegisterByCity(
            [FromBody] RegisterByCityRequest request,
            CancellationToken ct,
            [FromQuery] TemperatureUnit unit = TemperatureUnit.Celsius)
        {
            if (string.IsNullOrWhiteSpace(request.City))
                return BadRequest("O nome da cidade é obrigatório.");

            var userId = GetCurrentUserId();
            var result = await _registerByCity.ExecuteAsync(new RegisterByCityCommand(request.City, userId, unit), ct);
            return CreatedAtAction(nameof(GetHistory), new { city = result.City }, result);
        }

        /// <summary>Registra a temperatura atual a partir de coordenadas geográficas.</summary>
        [HttpPost("coordinates")]
        [ProducesResponseType(typeof(WeatherReadingDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<WeatherReadingDto>> RegisterByCoordinates(
            [FromBody] RegisterByCoordinatesRequest request,
            CancellationToken ct,
            [FromQuery] TemperatureUnit unit = TemperatureUnit.Celsius)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _registerByCoordinates.ExecuteAsync(
                    new RegisterByCoordinatesCommand(request.Latitude, request.Longitude, userId, unit), ct);

                return CreatedAtAction(nameof(GetHistory),
                    new { latitude = result.Latitude, longitude = result.Longitude }, result);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>Retorna o histórico de temperaturas dos últimos 30 dias.</summary>
        [HttpGet("history")]
        [ProducesResponseType(typeof(PagedResult<WeatherReadingDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PagedResult<WeatherReadingDto>>> GetHistory(
            [FromQuery] string? city,
            [FromQuery] double? latitude,
            [FromQuery] double? longitude,
            CancellationToken ct,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] TemperatureUnit unit = TemperatureUnit.Celsius)
        {
            try
            {
                var result = await _getHistory.ExecuteAsync(
                    new GetHistoryQuery(city, latitude, longitude, page, pageSize, unit), ct);

                return Ok(result);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private Guid? GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : null;
        }
    }

    public record RegisterByCityRequest(string City);
    public record RegisterByCoordinatesRequest(double Latitude, double Longitude);
}
