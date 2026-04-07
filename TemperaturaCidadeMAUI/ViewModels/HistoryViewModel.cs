using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TemperaturaCidadeMAUI.Helpers;
using TemperaturaCidadeMAUI.Models;
using TemperaturaCidadeMAUI.Services;

namespace TemperaturaCidadeMAUI.ViewModels;

public partial class HistoryViewModel : ObservableObject
{
    private readonly WeatherService _weatherService;
    private readonly AuthGuard _authGuard;

    private int _currentPage = 1;
    private int _totalPages = 0;
    private int _pageSize = 10;

    public HistoryViewModel(WeatherService weatherService, AuthGuard authGuard)
    {
        _weatherService = weatherService;
        _authGuard = authGuard;
    }

    // ========================
    // PROPRIEDADES (AUTO)
    // ========================

    [ObservableProperty]
    private ObservableCollection<WeatherHistoryItem> weatherHistory = [];

    [ObservableProperty]
    private string searchCity = string.Empty;

    [ObservableProperty]
    private string searchLatitude = string.Empty;

    [ObservableProperty]
    private string searchLongitude = string.Empty;

    [ObservableProperty]
    private int selectedUnitIndex;

    [ObservableProperty]
    private string resultMessage = string.Empty;

    [ObservableProperty]
    private bool showResultMessage;

    public string PaginationInfo => $"Página {_currentPage} de {_totalPages}";

    // ========================
    // COMMANDS
    // ========================

    [RelayCommand]
    public async Task Initialize()
    {
        var isAuth = await AuthGuard.IsAuthenticated();

        if (!isAuth)
        {
            await Shell.Current.GoToAsync("//login");
            return;
        }

        await Search();
    }

    [RelayCommand]
    public async Task Search()
    {
        try
        {
            ResultMessage = "Carregando...";
            ShowResultMessage = true;

            _currentPage = 1;

            var (lat, lon) = ParseCoordinates();

            var result = await _weatherService.GetHistoryAsync(
                string.IsNullOrWhiteSpace(SearchCity) ? null : SearchCity,
                lat,
                lon,
                SelectedUnitIndex,
                _currentPage,
                _pageSize);

            HandleResult(result);
        }
        catch (Exception ex)
        {
            ResultMessage = $"Erro: {ex.Message}";
            ShowResultMessage = true;
        }
    }

    [RelayCommand]
    public async Task NextPage()
    {
        if (_currentPage >= _totalPages) return;

        _currentPage++;
        await LoadPage();
    }

    [RelayCommand]
    public async Task PreviousPage()
    {
        if (_currentPage <= 1) return;

        _currentPage--;
        await LoadPage();
    }

    // ========================
    // MÉTODOS PRIVADOS
    // ========================

    private async Task LoadPage()
    {
        try
        {
            var (lat, lon) = ParseCoordinates();

            var result = await _weatherService.GetHistoryAsync(
                string.IsNullOrWhiteSpace(SearchCity) ? null : SearchCity,
                lat,
                lon,
                SelectedUnitIndex,
                _currentPage,
                _pageSize);

            if (result != null)
            {
                WeatherHistory = new ObservableCollection<WeatherHistoryItem>(
                    result.Items.Select(x => new WeatherHistoryItem(x)));

                OnPropertyChanged(nameof(PaginationInfo));
            }
        }
        catch (Exception ex)
        {
            ResultMessage = $"Erro ao carregar página: {ex.Message}";
            ShowResultMessage = true;
        }
    }

    private (double? lat, double? lon) ParseCoordinates()
    {
        double? lat = null;
        double? lon = null;

        if (!string.IsNullOrWhiteSpace(SearchLatitude) &&
            double.TryParse(SearchLatitude, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var parsedLat))
        {
            lat = parsedLat;
        }

        if (!string.IsNullOrWhiteSpace(SearchLongitude) &&
            double.TryParse(SearchLongitude, System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var parsedLon))
        {
            lon = parsedLon;
        }

        return (lat, lon);
    }

    private void HandleResult(PagedWeatherResponse? result)
    {
        if (result == null)
        {
            ResultMessage = "Erro ao buscar dados.";
            ShowResultMessage = true;
            return;
        }

        _totalPages = result.TotalPages;

        WeatherHistory = new ObservableCollection<WeatherHistoryItem>(
            result.Items.Select(x => new WeatherHistoryItem(x)));

        ResultMessage = result.Items.Count == 0
            ? "Nenhum resultado encontrado"
            : $"Total: {result.TotalCount} resultado(s)";

        ShowResultMessage = true;

        OnPropertyChanged(nameof(PaginationInfo));
    }
}

public class WeatherHistoryItem
{
    public string DisplayLocation { get; set; }
    public decimal Temperature { get; set; }
    public string Unit { get; set; }
    public DateTime RecordedAt { get; set; }

    public WeatherHistoryItem(ApiResponse response)
    {
        Temperature = response.Temperature;
        Unit = response.Unit;
        RecordedAt = response.RecordedAt;

        DisplayLocation =
            !string.IsNullOrWhiteSpace(response.City)
                ? response.City
                : response.Latitude.HasValue && response.Longitude.HasValue
                    ? $"{response.Latitude:F2}, {response.Longitude:F2}"
                    : "Local desconhecido";
    }
}