using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using TemperaturaCidadeMAUI.Models;
using TemperaturaCidadeMAUI.Services;

namespace TemperaturaCidadeMAUI.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly WeatherService _service;

        public HomeViewModel(WeatherService weather)
        {
            _service = weather;
        }

        [ObservableProperty]
        private string city;

        [ObservableProperty]
        private string latitude;

        [ObservableProperty]
        private string longitude;

        [ObservableProperty]
        private string result;

        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private int fromUnitCity;

        [ObservableProperty]
        private int fromUnitCoord;

        public enum TemperatureUnit
        {
            Celsius = 0,
            Fahrenheit = 1,
            Kelvin = 2
        }

        public bool IsNotBusy => !IsBusy;

        partial void OnIsBusyChanged(bool value)
        {
            OnPropertyChanged(nameof(IsNotBusy));
        }

        [RelayCommand]
        private async Task GetTemperatureByCity()
        {
            if (string.IsNullOrWhiteSpace(City))
            {
                Result = "Informe uma cidade.";
                return;
            }

            var unit = ((TemperatureUnit)FromUnitCity).ToString();

            try
            {
                IsBusy = true;

                var response = await _service.GetByCityAsync(City, unit);

                if (response == null)
                {
                    Result = "Erro ao buscar dados.";
                    return;
                }

                Result = FormatResult(response);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GetTemperatureByCoordinates()
        {
            if (!double.TryParse(Latitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lat) ||
                !double.TryParse(Longitude, NumberStyles.Any, CultureInfo.InvariantCulture, out var lon))
            {
                Result = "Latitude/Longitude inválidas.";
                return;
            }

            var unit = ((TemperatureUnit)FromUnitCoord).ToString();

            try
            {
                IsBusy = true;

                var response = await _service.GetByCoordinatesAsync(lat, lon, unit);

                if (response == null)
                {
                    Result = "Erro ao buscar dados.";
                    return;
                }

                Result = FormatResult(response);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// Formata a resposta da API para exibição
        private string FormatResult(ApiResponse r)
        {
            var local = r.City ?? $"Lat: {r.Latitude}, Lon: {r.Longitude}";

            return $"{local}\n" +
                   $"Temp: {r.Temperature} {r.Unit}\n" +
                   $"Data: {r.RecordedAt:dd/MM/yyyy HH:mm}";
        }
    }
}
