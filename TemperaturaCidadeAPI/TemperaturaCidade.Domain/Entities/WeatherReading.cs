using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Domain.Entities
{
    public class WeatherReading
    {
        public Guid Id { get; private set; }
        public string? City { get; private set; }
        public double? Latitude { get; private set; }
        public double? Longitude { get; private set; }
        public decimal Temperature { get; private set; }
        public TemperatureUnit Unit { get; private set; }
        public DateTime RecordedAt { get; private set; }
        public Guid? UserId { get; private set; }

        protected WeatherReading() { } // EF Core

        public static WeatherReading ForCity(string city, decimal temperature, TemperatureUnit unit = TemperatureUnit.Celsius, Guid? userId = null)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("Nome da cidade não pode ser vazio.", nameof(city));

            return new WeatherReading
            {
                Id = Guid.NewGuid(),
                City = city.Trim(),
                Temperature = temperature,
                Unit = unit,
                RecordedAt = DateTime.UtcNow,
                UserId = userId
            };
        }

        public static WeatherReading ForCoordinates(double latitude, double longitude, decimal temperature, TemperatureUnit unit = TemperatureUnit.Celsius, Guid? userId = null)
        {
            return new WeatherReading
            {
                Id = Guid.NewGuid(),
                Latitude = latitude,
                Longitude = longitude,
                Temperature = temperature,
                Unit = unit,
                RecordedAt = DateTime.UtcNow,
                UserId = userId
            };
        }
    }
}
