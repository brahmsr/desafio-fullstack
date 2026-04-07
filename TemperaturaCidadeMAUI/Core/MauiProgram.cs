using Microsoft.Extensions.Logging;
using TemperaturaCidadeMAUI.Helpers;
using TemperaturaCidadeMAUI.Services;
using TemperaturaCidadeMAUI.ViewModels;
using TemperaturaCidadeMAUI.Views;

namespace TemperaturaCidadeMAUI.Core
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

#if ANDROID
            var baseAddress = "http://10.0.2.2:5000/";
#else
        var baseAddress = "http://localhost:5000/";
#endif
            builder.Services.AddSingleton(new HttpClient
            {
                BaseAddress = new Uri(baseAddress)
            });

            //  Services
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<WeatherService>();
            builder.Services.AddSingleton<AuthGuard>();


            //  ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<HistoryViewModel>();

            //  Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<HistoryPage>();

            //  Shell
            builder.Services.AddSingleton<AppShell>();


            return builder.Build();
        }
    }
}
