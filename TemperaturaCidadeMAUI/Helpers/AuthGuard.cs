using TemperaturaCidadeMAUI.Services;

namespace TemperaturaCidadeMAUI.Helpers
{
    public class AuthGuard
    {
        private readonly AuthService _auth;
        private readonly HttpClient _http;

        public AuthGuard(AuthService auth)
        {
            _auth = auth;
            _http = new HttpClient
            {
                BaseAddress = new Uri("http://localhost:5000")
            };
        }

        public static async Task<bool> IsAuthenticated()
        {
            var token = await SecureStorage.GetAsync("jwt_token");
            return !string.IsNullOrEmpty(token);
        }

        public async Task AddAuthHeader()
        {
            var token = await _auth.GetToken();

            if (token != null)
            {
                _http.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
