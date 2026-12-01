using NuviaApp.Pages;
using NuviaApp.Services;

namespace NuviaApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            Page inicio = SesionNuvia.Activa
                ? new AppShell()
                : new NavigationPage(new LoginPage());
            return new Window(inicio) { Title = "Nuvia" };
        }
    }
}