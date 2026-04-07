using Microsoft.Maui.Controls;

namespace TemperaturaCidadeMAUI
{
    public partial class App : Application
    {
        public App(AppShell shell)
        {
            InitializeComponent();

            MainPage = shell;
        }
    }
}
