using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TemperaturaCidadeMAUI.Services;

namespace TemperaturaCidadeMAUI.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string email;

    [ObservableProperty]
    private string password;

    [ObservableProperty]
    private string message;

    public bool IsNotBusy => !IsBusy;

    public IAsyncRelayCommand LoginCommand { get; }

    public LoginViewModel(AuthService authService)
    {
        _authService = authService;

        LoginCommand = new AsyncRelayCommand(OnLogin, () => IsNotBusy);
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotBusy));
        LoginCommand.NotifyCanExecuteChanged();
    }

    private async Task OnLogin()
    {
        IsBusy = true;
        Message = string.Empty;

        try
        {
            var response = await _authService.Login(Email, Password);

            if (response != null && !string.IsNullOrEmpty(response.Token))
            {
                Message = "Login bem-sucedido!";

                await Shell.Current.GoToAsync("//home");
            }
            else
            {
                Message = "Login ou senha inválidos.";
            }
        }
        catch (Exception ex)
        {
            Message = $"Erro: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}