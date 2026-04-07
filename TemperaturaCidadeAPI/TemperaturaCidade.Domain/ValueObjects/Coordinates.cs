using System.Globalization;
using TemperaturaCidade.Domain.Exceptions;

namespace TemperaturaCidade.Domain.ValueObjects
{
    public sealed record Coordinates
    {
        public double Latitude { get; }
        public double Longitude { get; }

        public Coordinates(double latitude, double longitude)
        {
            if (latitude < -90 || latitude > 90)
                throw new DomainException($"Latitude inválida: {latitude}. Deve estar entre -90 e 90.");

            if (longitude < -180 || longitude > 180)
                throw new DomainException($"Longitude inválida: {longitude}. Deve estar entre -180 e 180.");

            Latitude = latitude;
            Longitude = longitude;
        }

        public override string ToString() =>
            $"{Latitude.ToString(CultureInfo.InvariantCulture)},{Longitude.ToString(CultureInfo.InvariantCulture)}";
    }
}
