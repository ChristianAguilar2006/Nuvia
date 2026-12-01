using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using NuviaApp.Models;

namespace NuviaApp.Services;

public class NuviaApiClient
{
    public static NuviaApiClient Instancia { get; } = new();

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _http;

    public NuviaApiClient()
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl()),
            Timeout = TimeSpan.FromSeconds(20)
        };
    }

    public Task<ApiResult<JsonElement>> RegistrarAsync(string nombreUsuario, string email, string password) =>
        EnviarAsync<JsonElement>(HttpMethod.Post, "api/auth/register", new { nombreUsuario, email, password });

    public Task<ApiResult<TokenResponse>> LoginAsync(string email, string password) =>
        EnviarAsync<TokenResponse>(HttpMethod.Post, "api/auth/login", new { email, password });

    public Task<ApiResult<UsuarioSesion>> MeAsync() =>
        EnviarAsync<UsuarioSesion>(HttpMethod.Get, "api/auth/me");

    public Task<ApiResult<CuentaHogar>> ObtenerCuentaAsync() =>
        EnviarAsync<CuentaHogar>(HttpMethod.Get, "api/cuenta-hogar");

    public Task<ApiResult<CuentaHogar>> GuardarHogarAsync(decimal presupuesto, List<string> restricciones, int tamanoHogar) =>
        EnviarAsync<CuentaHogar>(HttpMethod.Post, "api/cuenta-hogar", new { presupuesto, restricciones, tamanoHogar });

    public Task<ApiResult<List<AlimentoItem>>> ObtenerAlimentosAsync(string? nombre)
    {
        var url = string.IsNullOrWhiteSpace(nombre)
            ? "api/alimentos"
            : "api/alimentos?nombre=" + Uri.EscapeDataString(nombre.Trim());
        return EnviarAsync<List<AlimentoItem>>(HttpMethod.Get, url);
    }

    public Task<ApiResult<AlimentoItem>> ObtenerAlimentoAsync(int idAlimento) =>
        EnviarAsync<AlimentoItem>(HttpMethod.Get, $"api/alimentos/{idAlimento}");

    public Task<ApiResult<List<OfertaItem>>> ObtenerOfertasAsync(int idAlimento) =>
        EnviarAsync<List<OfertaItem>>(HttpMethod.Get, $"api/alimentos/{idAlimento}/negocios");

    public Task<ApiResult<List<CompraItem>>> ObtenerComprasAsync() =>
        EnviarAsync<List<CompraItem>>(HttpMethod.Get, "api/compras");

    public Task<ApiResult<CompraItem>> AgregarCompraAsync(int idAlimento, int idUsuario) =>
        EnviarAsync<CompraItem>(HttpMethod.Post, "api/compras", new { idAlimento, idUsuario });

    public Task<ApiResult<CompraItem>> ActualizarCompradoAsync(int idCompras, bool comprado) =>
        EnviarAsync<CompraItem>(HttpMethod.Patch, $"api/compras/{idCompras}/comprado", new { comprado });

    private async Task<ApiResult<T>> EnviarAsync<T>(HttpMethod method, string url, object? body = null)
    {
        try
        {
            using var request = new HttpRequestMessage(method, url);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body, options: JsonOptions);
            }

            var token = SesionNuvia.Token;
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            using var response = await _http.SendAsync(request);
            var texto = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return ApiResult<T>.Fallo((int)response.StatusCode, LeerError((int)response.StatusCode, texto));
            }

            if (string.IsNullOrWhiteSpace(texto))
            {
                return ApiResult<T>.Exito(default, (int)response.StatusCode);
            }

            var data = JsonSerializer.Deserialize<T>(texto, JsonOptions);
            return ApiResult<T>.Exito(data, (int)response.StatusCode);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fallo(0, "No se pudo conectar con la API. Comprueba que esté en ejecución.");
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Fallo(0, "La API tardó demasiado en responder.");
        }
        catch (JsonException)
        {
            return ApiResult<T>.Fallo(0, "La API devolvió una respuesta inesperada.");
        }
    }

    private static string LeerError(int status, string texto)
    {
        if (!string.IsNullOrWhiteSpace(texto))
        {
            try
            {
                using var json = JsonDocument.Parse(texto);
                if (json.RootElement.TryGetProperty("mensaje", out var mensaje)
                    && mensaje.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(mensaje.GetString()))
                {
                    return mensaje.GetString()!;
                }
            }
            catch (JsonException)
            {
            }
        }

        return status switch
        {
            400 => "Revisa los datos e inténtalo de nuevo.",
            401 => "Correo o contraseña incorrectos.",
            404 => "No se encontró lo que buscabas.",
            409 => "Ese correo ya está registrado.",
            _ => "No se pudo completar la solicitud."
        };
    }

    private static string BaseUrl()
    {
#if ANDROID
        return "http://10.0.2.2:5228/";
#else
        return "http://localhost:5228/";
#endif
    }
}
