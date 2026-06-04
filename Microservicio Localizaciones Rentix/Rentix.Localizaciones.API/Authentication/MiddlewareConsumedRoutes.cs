namespace Rentix.Localizaciones.API.Authentication;

/// <summary>
/// Rutas consumidas por Middleware.Rentix.Interno con <c>X-Internal-Service-Key</c>.
/// </summary>
public static class MiddlewareConsumedRoutes
{
    public static bool IsMatch(PathString path)
    {
        var value = path.Value ?? string.Empty;

        if (value.StartsWith("/api/v2/booking", StringComparison.OrdinalIgnoreCase))
            return true;

        return IsInternoLocalizacionesRoute(value)
            || IsInternoCiudadesRoute(value)
            || IsInternoPaisesRoute(value);
    }

    private static bool IsInternoLocalizacionesRoute(string path) =>
        path.Contains("/interno/localizaciones", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoCiudadesRoute(string path) =>
        path.Contains("/interno/ciudades", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoPaisesRoute(string path) =>
        path.Contains("/interno/paises", StringComparison.OrdinalIgnoreCase);
}
