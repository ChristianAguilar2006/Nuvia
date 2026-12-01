using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class CatalogoPage : ContentPage
{
    private string? _busqueda;
    private bool _cargando;

    public CatalogoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Cargar(_busqueda);
    }

    private async void OnBuscar(object? sender, EventArgs e)
    {
        var texto = BusquedaBar.Text?.Trim();
        if (texto is { Length: > 100 })
        {
            await DisplayAlertAsync("Catálogo", "La búsqueda admite hasta 100 caracteres.", "Cerrar");
            return;
        }

        _busqueda = string.IsNullOrEmpty(texto) ? null : texto;
        await Cargar(_busqueda);
    }

    private async void OnLimpiar(object? sender, EventArgs e)
    {
        BusquedaBar.Text = string.Empty;
        _busqueda = null;
        await Cargar(null);
    }

    private async void OnSeleccion(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not AlimentoItem alimento)
        {
            return;
        }

        Lista.SelectedItem = null;
        await Navigation.PushAsync(new DetalleAlimentoPage(alimento.IdAlimento));
    }

    private async Task Cargar(string? nombre)
    {
        if (_cargando)
        {
            return;
        }

        _cargando = true;
        Cargando.IsRunning = true;
        VacioLabel.IsVisible = false;
        try
        {
            var alimentos = await NuviaApiClient.Instancia.ObtenerAlimentosAsync(nombre);
            if (await Navegacion.SesionExpirada(this, alimentos))
            {
                return;
            }

            if (!alimentos.Ok)
            {
                Lista.ItemsSource = Array.Empty<AlimentoItem>();
                VacioLabel.Text = alimentos.Error ?? "No se pudo cargar el catálogo.";
                VacioLabel.IsVisible = true;
                return;
            }

            var lista = alimentos.Data ?? [];
            Lista.ItemsSource = lista;
            var buscando = !string.IsNullOrEmpty(nombre);
            AyudaLabel.Text = buscando
                ? $"Resultados para «{nombre}»."
                : "Al entrar se muestran los primeros 5 alimentos.";
            VacioLabel.Text = buscando
                ? "No hay alimentos con ese nombre."
                : "Todavía no hay alimentos en el catálogo.";
            VacioLabel.IsVisible = lista.Count == 0;
        }
        finally
        {
            Cargando.IsRunning = false;
            _cargando = false;
        }
    }
}
