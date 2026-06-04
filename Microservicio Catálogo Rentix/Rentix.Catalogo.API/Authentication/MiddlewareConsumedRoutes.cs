namespace Rentix.Catalogo.API.Authentication;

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

        return IsInternoVehiculosRoute(value)
            || IsInternoExtrasRoute(value)
            || IsInternoMarcasRoute(value)
            || IsInternoCategoriasRoute(value);
    }

    private static bool IsInternoVehiculosRoute(string path) =>
        path.Contains("/interno/vehiculos", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoExtrasRoute(string path) =>
        path.Contains("/interno/extras", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoMarcasRoute(string path) =>
        path.Contains("/interno/marcas-vehiculo", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoCategoriasRoute(string path) =>
        path.Contains("/interno/categorias-vehiculo", StringComparison.OrdinalIgnoreCase);
}
