using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TemperaturaCidadeMAUI.Models;

namespace TemperaturaCidadeMAUI.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        /// <summary>
        /// Realiza o login do usuário e armazena o token JWT de forma segura.
        /// </summary> 
        public async Task<LoginResponse?> Login(string email, string password)
        {

            var response = await _httpClient.PostAsJsonAsync("http://localhost:5000/api/auth/login", new { email = email, password = password });

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            await SecureStorage.SetAsync("jwt_token", result.Token);
            await SecureStorage.SetAsync("user_email", result.Email);

            return result;
        }

        public async Task<string?> GetToken()
        {
            return await SecureStorage.GetAsync("jwt_token");
        }

        public async Task Logout()
        {
            SecureStorage.Remove("jwt_token");
            SecureStorage.Remove("user_email");

            await Shell.Current.GoToAsync("//login");
        }
    }
}
