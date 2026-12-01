namespace NuviaApp.Services;

public static class SesionNuvia
{
    private const string TokenKey = "access_token";
    private const string NombreKey = "nombre_usuario";

    public static bool Activa => !string.IsNullOrEmpty(Token);

    public static string? Token
    {
        get
        {
            var token = Preferences.Get(TokenKey, string.Empty);
            return string.IsNullOrEmpty(token) ? null : token;
        }
    }

    public static string Nombre => Preferences.Get(NombreKey, string.Empty);

    public static void Iniciar(string token, string nombre)
    {
        Preferences.Set(TokenKey, token);
        Preferences.Set(NombreKey, nombre);
    }

    public static void Cerrar()
    {
        Preferences.Remove(TokenKey);
        Preferences.Remove(NombreKey);
    }
}
