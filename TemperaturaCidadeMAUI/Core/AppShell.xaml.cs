using TemperaturaCidadeMAUI.Services;
using TemperaturaCidadeMAUI.Views;

namespace TemperaturaCidadeMAUI
{
    public partial class AppShell : Shell
    {
        private readonly AuthService _authService;

        public AppShell(LoginPage loginPage, HomePage homePage, HistoryPage historyPage, AuthService authService)
        {
            InitializeComponent();
            _authService = authService;

            // Login é o primeiro item — Shell inicia aqui por padrão
            Items.Add(new ShellContent
            {
                Content = loginPage,
                Route = "login",
                FlyoutItemIsVisible = false
            });

            var homeItem = new FlyoutItem { Title = "🏠 Home", Route = "home" };
            homeItem.Items.Add(new ShellContent { Content = homePage, Route = "home" });
            Items.Add(homeItem);

            var historyItem = new FlyoutItem { Title = "📋 Histórico", Route = "history" };
            historyItem.Items.Add(new ShellContent { Content = historyPage, Route = "history" });
            Items.Add(historyItem);
        }

        private async void OnSairClicked(object sender, EventArgs e)
        {
            await _authService.Logout();
        }
    }
}
