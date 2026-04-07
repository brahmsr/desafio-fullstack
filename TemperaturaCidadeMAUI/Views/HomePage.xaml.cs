using TemperaturaCidadeMAUI.Helpers;
using TemperaturaCidadeMAUI.ViewModels;

namespace TemperaturaCidadeMAUI.Views;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel homeViewModel)
    {
        InitializeComponent();
        BindingContext = homeViewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var isAuth = await AuthGuard.IsAuthenticated();

        if (!isAuth)
            await Shell.Current.GoToAsync("//login");
    }
}