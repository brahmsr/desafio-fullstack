using TemperaturaCidade.Domain.Enums;

namespace TemperaturaCidade.Domain.Services
{
    public static class TemperatureConverter
    {
        public static decimal Convert(decimal celsius, TemperatureUnit targetUnit) => targetUnit switch
        {
            TemperatureUnit.Celsius    => celsius,
            TemperatureUnit.Fahrenheit => celsius * 9 / 5 + 32,
            TemperatureUnit.Kelvin     => celsius + 273.15m,
            _ => throw new ArgumentOutOfRangeException(nameof(targetUnit))
        };
    }
}
