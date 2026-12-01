using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class ComprasPage : ContentPage
{
    private bool _cargandoLista;
    private bool _actualizando;

    public ComprasPage()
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
        if (_cargandoLista)
        {
            return;
        }

        _cargandoLista = true;
        Cargando.IsRunning = true;
        try
        {
            var compras = await NuviaApiClient.Instancia.ObtenerComprasAsync();
            if (await Navegacion.SesionExpirada(this, compras))
            {
                return;
            }

            if (!compras.Ok)
            {
                Lista.ItemsSource = Array.Empty<CompraItem>();
                VacioLabel.Text = compras.Error ?? "No se pudo cargar la lista de compras.";
                VacioLabel.IsVisible = true;
                return;
            }

            var lista = compras.Data ?? [];
            Lista.ItemsSource = lista;
            VacioLabel.Text = "No tienes compras. Busca un alimento en el catálogo.";
            VacioLabel.IsVisible = lista.Count == 0;
        }
        finally
        {
            Cargando.IsRunning = false;
            _cargandoLista = false;
        }
    }

    private async void OnToggle(object? sender, ToggledEventArgs e)
    {
        if (_cargandoLista || _actualizando || sender is not Switch interruptor)
        {
            return;
        }

        if (interruptor.BindingContext is not CompraItem compra || compra.Comprado == e.Value)
        {
            return;
        }

        _actualizando = true;
        try
        {
            var actualizada = await NuviaApiClient.Instancia.ActualizarCompradoAsync(compra.IdCompras, e.Value);
            if (await Navegacion.SesionExpirada(this, actualizada))
            {
                return;
            }

            if (!actualizada.Ok)
            {
                interruptor.IsToggled = compra.Comprado;
                await DisplayAlertAsync("Compras", actualizada.Error ?? "No se pudo actualizar la compra.", "Cerrar");
                return;
            }

            compra.Comprado = e.Value;
        }
        finally
        {
            _actualizando = false;
        }
    }
}
