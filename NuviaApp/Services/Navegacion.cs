using NuviaApp.Models;
using NuviaApp.Pages;

namespace NuviaApp.Services;

public static class Navegacion
{
    public static void IrAInicio() => Cambiar(new AppShell());

    public static void IrALogin() => Cambiar(new NavigationPage(new LoginPage()));

    public static async Task<bool> SesionExpirada<T>(Page page, ApiResult<T> resultado)
    {
        if (resultado.Status != 401)
        {
            return false;
        }

        SesionNuvia.Cerrar();
        await page.DisplayAlertAsync("Sesión", "Tu sesión expiró. Vuelve a iniciar sesión.", "Cerrar");
        IrALogin();
        return true;
    }

    private static void Cambiar(Page pagina)
    {
        var ventana = Application.Current?.Windows.FirstOrDefault();
        if (ventana is not null)
        {
            ventana.Page = pagina;
        }
    }
}
