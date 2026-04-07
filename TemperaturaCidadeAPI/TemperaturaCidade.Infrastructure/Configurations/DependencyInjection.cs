using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TemperaturaCidade.Application.Features.Auth.Login;
using TemperaturaCidade.Application.Features.Auth.Register;
using TemperaturaCidade.Application.Features.Weather.GetHistory;
using TemperaturaCidade.Application.Features.Weather.RegisterByCity;
using TemperaturaCidade.Application.Features.Weather.RegisterByCoordinates;
using TemperaturaCidade.Application.Interfaces;
using TemperaturaCidade.Infrastructure.External;
using TemperaturaCidade.Infrastructure.Persistence;
using TemperaturaCidade.Infrastructure.Providers;
using TemperaturaCidade.Infrastructure.Repositories;
using TemperaturaCidade.Infrastructure.Services;

namespace TemperaturaCidade.Infrastructure.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Banco de dados
            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            // Repositórios
            services.AddScoped<IWeatherRepository, WeatherRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            // Serviços de autenticação
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IPasswordHasher, PasswordHasher>();

            // escolha entre WeatherProvider = "Fake" | "OpenWeather"
            var providerName = config["WeatherProvider"] ?? "Fake";

            if (providerName.Equals("OpenWeather", StringComparison.OrdinalIgnoreCase))
            {
                var baseUrl = config["OpenWeatherMap:BaseUrl"] ?? "https://api.openweathermap.org/data/2.5/";
                services.AddHttpClient<OpenWeatherClient>(client =>
                    client.BaseAddress = new Uri(baseUrl));

                services.AddScoped<IWeatherProvider, OpenWeatherProvider>();
            }
            else
            {
                services.AddScoped<IWeatherProvider, FakeWeatherProvider>();
            }

            // Handlers
            services.AddScoped<RegisterByCityHandler>();
            services.AddScoped<RegisterByCoordinatesHandler>();
            services.AddScoped<GetHistoryHandler>();
            services.AddScoped<RegisterUserHandler>();
            services.AddScoped<LoginHandler>();

            return services;
        }
    }
}
