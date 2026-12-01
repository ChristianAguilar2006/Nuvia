using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnCrear(object? sender, EventArgs e)
    {
        var nombre = NombreEntry.Text?.Trim() ?? string.Empty;
        var correo = CorreoEntry.Text?.Trim() ?? string.Empty;
        var clave = ClaveEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 50)
        {
            MostrarError("Escribe un nombre de hasta 50 caracteres.");
            return;
        }

        if (string.IsNullOrWhiteSpace(correo) || !correo.Contains('@') || correo.Length > 80)
        {
            MostrarError("Escribe un correo válido.");
            return;
        }

        if (clave.Length < 6)
        {
            MostrarError("La contraseña debe tener al menos 6 caracteres.");
            return;
        }

        CrearButton.IsEnabled = false;
        Cargando.IsVisible = true;
        Cargando.IsRunning = true;
        ErrorLabel.IsVisible = false;
        try
        {
            var registro = await NuviaApiClient.Instancia.RegistrarAsync(nombre, correo, clave);
            if (!registro.Ok)
            {
                MostrarError(registro.Error ?? "No se pudo crear la cuenta.");
                return;
            }

            await DisplayAlertAsync("Cuenta creada", "Ya puedes iniciar sesión.", "Continuar");
            await Navigation.PopAsync();
        }
        finally
        {
            CrearButton.IsEnabled = true;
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
