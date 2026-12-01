using System.Globalization;
using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class CuentaPage : ContentPage
{
    public CuentaPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Cargar();
    }

    private async Task Cargar()
    {
        Cargando.IsRunning = true;
        var cuenta = await NuviaApiClient.Instancia.ObtenerCuentaAsync();
        Cargando.IsRunning = false;
        if (await Navegacion.SesionExpirada(this, cuenta))
        {
            return;
        }

        if (!cuenta.Ok || cuenta.Data is null)
        {
            await DisplayAlertAsync("Cuenta", cuenta.Error ?? "No se pudo cargar la cuenta.", "Cerrar");
            return;
        }

        NombreLabel.Text = cuenta.Data.NombreUsuario;
        CorreoLabel.Text = cuenta.Data.Email;
        PresupuestoLabel.Text = cuenta.Data.PresupuestoTexto;
        TamanoLabel.Text = cuenta.Data.TamanoHogar.ToString(CultureInfo.InvariantCulture);
        RestriccionesLabel.Text = cuenta.Data.RestriccionesTexto;
        PresupuestoEntry.Text = cuenta.Data.Presupuesto.ToString("0.00", CultureInfo.InvariantCulture);
        TamanoEntry.Text = cuenta.Data.TamanoHogar.ToString(CultureInfo.InvariantCulture);
        RestriccionesEditor.Text = string.Join(Environment.NewLine, cuenta.Data.Restricciones);
        if (!string.IsNullOrWhiteSpace(cuenta.Data.NombreUsuario) && SesionNuvia.Token is string token)
        {
            SesionNuvia.Iniciar(token, cuenta.Data.NombreUsuario);
        }
    }

    private async void OnGuardar(object? sender, EventArgs e)
    {
        if (!TryLeerHogar(out var presupuesto, out var restricciones, out var tamano, out var error))
        {
            MostrarError(error);
            return;
        }

        ErrorLabel.IsVisible = false;
        GuardarButton.IsEnabled = false;
        try
        {
            var guardado = await NuviaApiClient.Instancia.GuardarHogarAsync(presupuesto, restricciones, tamano);
            if (await Navegacion.SesionExpirada(this, guardado))
            {
                return;
            }

            if (!guardado.Ok)
            {
                MostrarError(guardado.Error ?? "No se pudo guardar el hogar.");
                return;
            }

            await DisplayAlertAsync("Hogar", "Hogar actualizado.", "Cerrar");
            await Cargar();
        }
        finally
        {
            GuardarButton.IsEnabled = true;
        }
    }

    private void OnSalir(object? sender, EventArgs e)
    {
        SesionNuvia.Cerrar();
        Navegacion.IrALogin();
    }

    private bool TryLeerHogar(out decimal presupuesto, out List<string> restricciones, out int tamano, out string error)
    {
        presupuesto = 0;
        tamano = 0;
        var texto = (PresupuestoEntry.Text ?? string.Empty).Trim().Replace(',', '.');
        if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, out presupuesto)
            || presupuesto < 0
            || decimal.Round(presupuesto, 2) != presupuesto)
        {
            restricciones = [];
            error = "El presupuesto semanal debe ser un número mayor o igual a 0, con máximo dos decimales.";
            return false;
        }

        if (!int.TryParse(TamanoEntry.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out tamano) || tamano < 1)
        {
            restricciones = [];
            error = "El tamaño del hogar debe ser al menos 1.";
            return false;
        }

        restricciones = (RestriccionesEditor.Text ?? string.Empty)
            .Split(['\n', '\r', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => item.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        error = string.Empty;
        return true;
    }

    private void MostrarError(string mensaje)
    {
        ErrorLabel.Text = mensaje;
        ErrorLabel.IsVisible = true;
    }
}
