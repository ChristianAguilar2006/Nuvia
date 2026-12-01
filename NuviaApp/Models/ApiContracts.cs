using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace NuviaApp.Models;

public class TokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = string.Empty;
    public long ExpiresIn { get; set; }
}

public class UsuarioSesion
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class CuentaHogar
{
    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
    public List<string> Restricciones { get; set; } = [];
    public int TamanoHogar { get; set; }

    public string PresupuestoTexto => Presupuesto.ToString("0.00");
    public string RestriccionesTexto => Restricciones.Count == 0
        ? "Sin restricciones"
        : string.Join(", ", Restricciones);
}

public class AlimentoItem
{
    public int IdAlimento { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string Resumen => $"{Categoria} · {Cantidad:0.###} {UnidadMedida}";
}

public class OfertaItem
{
    public int IdAlimento { get; set; }
    public int IdUsuario { get; set; }
    public string NombreNegocio { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string PrecioTexto => Precio.ToString("0.00");
}

public class CompraItem : INotifyPropertyChanged
{
    public int IdCompras { get; set; }
    public int IdAlimento { get; set; }
    public int IdUsuario { get; set; }
    public string NombreAlimento { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string NombreNegocio { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public DateTimeOffset FechaAnadido { get; set; }

    private bool _comprado;
    public bool Comprado
    {
        get => _comprado;
        set
        {
            if (_comprado == value)
            {
                return;
            }

            _comprado = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(Estado));
        }
    }

    public string Estado => Comprado ? "Comprada" : "Pendiente";
    public string NegocioTexto => $"{NombreNegocio} · {Sector}";
    public string Detalle => $"{Cantidad:0.###} {UnidadMedida} · {Precio:0.00}";
    public string FechaTexto => FechaAnadido.ToLocalTime().ToString("dd/MM/yyyy HH:mm");

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? nombre = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
}

public class ApiResult<T>
{
    public bool Ok { get; init; }
    public int Status { get; init; }
    public T? Data { get; init; }
    public string? Error { get; init; }

    public static ApiResult<T> Exito(T? data, int status) => new()
    {
        Ok = true,
        Status = status,
        Data = data
    };

    public static ApiResult<T> Fallo(int status, string error) => new()
    {
        Ok = false,
        Status = status,
        Error = error
    };
}
