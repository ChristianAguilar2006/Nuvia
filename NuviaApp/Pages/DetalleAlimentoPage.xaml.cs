using NuviaApp.Models;
using NuviaApp.Services;

namespace NuviaApp.Pages;

public partial class DetalleAlimentoPage : ContentPage
{
    private readonly int _idAlimento;
    private bool _comprando;

    public DetalleAlimentoPage(int idAlimento)
    {
        InitializeComponent();
        _idAlimento = idAlimento;
        BindingContext = new DetalleVista();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Cargar();
    }

    private async Task Cargar()
    {
        Cargando.IsRunning = true;
        var alimentoTask = NuviaApiClient.Instancia.ObtenerAlimentoAsync(_idAlimento);
        var ofertasTask = NuviaApiClient.Instancia.ObtenerOfertasAsync(_idAlimento);
        await Task.WhenAll(alimentoTask, ofertasTask);
        Cargando.IsRunning = false;

        var alimento = await alimentoTask;
        if (await Navegacion.SesionExpirada(this, alimento))
        {
            return;
        }

        if (!alimento.Ok || alimento.Data is null)
        {
            await DisplayAlertAsync("Alimento", alimento.Error ?? "El alimento no existe.", "Cerrar");
            await Navigation.PopAsync();
            return;
        }

        Title = alimento.Data.Nombre;
        NombreLabel.Text = alimento.Data.Nombre;
        CategoriaLabel.Text = alimento.Data.Categoria;
        CantidadLabel.Text = $"{alimento.Data.Cantidad:0.###} {alimento.Data.UnidadMedida}";

        var ofertas = await ofertasTask;
        if (await Navegacion.SesionExpirada(this, ofertas))
        {
            return;
        }

        var lista = ofertas.Ok ? ofertas.Data ?? [] : [];
        ((DetalleVista)BindingContext).Ofertas = lista;
        VacioLabel.Text = ofertas.Ok
            ? "Ningún negocio ofrece este alimento."
            : ofertas.Error ?? "No se pudieron cargar los negocios.";
        VacioLabel.IsVisible = lista.Count == 0;
    }

    private async void OnComprar(object? sender, EventArgs e)
    {
        if (_comprando || sender is not BindableObject { BindingContext: OfertaItem oferta })
        {
            return;
        }

        _comprando = true;
        try
        {
            var compra = await NuviaApiClient.Instancia.AgregarCompraAsync(oferta.IdAlimento, oferta.IdUsuario);
            if (await Navegacion.SesionExpirada(this, compra))
            {
                return;
            }

            if (!compra.Ok || compra.Data is null)
            {
                await DisplayAlertAsync("Compra", compra.Error ?? "No se pudo añadir la compra.", "Cerrar");
                return;
            }

            await DisplayAlertAsync("Compra", $"{compra.Data.NombreAlimento} se añadió a tu lista.", "Ver compras");
            await Shell.Current.GoToAsync("//compras");
        }
        finally
        {
            _comprando = false;
        }
    }

    private sealed class DetalleVista : System.ComponentModel.INotifyPropertyChanged
    {
        private List<OfertaItem> _ofertas = [];
        public List<OfertaItem> Ofertas
        {
            get => _ofertas;
            set
            {
                _ofertas = value;
                PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(nameof(Ofertas)));
            }
        }

        public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;
    }
}
