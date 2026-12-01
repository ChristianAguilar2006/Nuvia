using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
    }

    private async void OnEntrar(object? sender, EventArgs e)
    {
        var correo = CorreoEntry.Text?.Trim() ?? string.Empty;
        var clave = ClaveEntry.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@'))
        {
            MostrarError("Escribe un correo válido.");
            return;
        }

        if (clave.Length < 6)
        {
            MostrarError("La contraseña debe tener al menos 6 caracteres.");
            return;
        }

        var entro = false;
        await Ejecutar(async () =>
        {
            var login = await NuviaApiClient.Instancia.LoginAsync(correo, clave);
            if (!login.Ok || string.IsNullOrWhiteSpace(login.Data?.AccessToken))
            {
                MostrarError(login.Error ?? "No se pudo iniciar sesión.");
                return;
            }

            SesionNuvia.Iniciar(login.Data.AccessToken, correo);
            var me = await NuviaApiClient.Instancia.MeAsync();
            if (me.Ok && !string.IsNullOrWhiteSpace(me.Data?.NombreUsuario))
            {
                SesionNuvia.Iniciar(login.Data.AccessToken, me.Data.NombreUsuario);
            }

            entro = true;
        });

        if (entro)
        {
            Navegacion.IrAInicio();
        }
    }

    private async void OnRegistrar(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }

    private async Task Ejecutar(Func<Task> accion)
    {
        ErrorLabel.IsVisible = false;
        EntrarButton.IsEnabled = false;
        Cargando.IsVisible = true;
        Cargando.IsRunning = true;
        try
        {
            await accion();
        }
        finally
        {
            EntrarButton.IsEnabled = true;
            Cargando.IsRunning = false;
            Cargando.IsVisible = false;
        }
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
