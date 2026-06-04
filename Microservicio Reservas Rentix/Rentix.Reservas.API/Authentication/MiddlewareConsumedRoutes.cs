namespace Rentix.Reservas.API.Authentication;

/// <summary>
/// Rutas consumidas por Middleware.Rentix.Interno (o Booking V2) con <c>X-Internal-Service-Key</c>.
/// </summary>
public static class MiddlewareConsumedRoutes
{
    public static bool IsMatch(PathString path)
    {
        var value = path.Value ?? string.Empty;

        if (value.StartsWith("/api/v2/booking", StringComparison.OrdinalIgnoreCase))
            return true;

        return IsV1InternoReservasRoute(value);
    }

    private static bool IsV1InternoReservasRoute(string path)
    {
        if (!path.Contains("/api/v1", StringComparison.OrdinalIgnoreCase))
            return false;

        if (path.Contains("/reservas-extras", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/reservas-conductores", StringComparison.OrdinalIgnoreCase)
            || path.Contains("/facturas", StringComparison.OrdinalIgnoreCase))
            return true;

        return path.Contains("/reservas", StringComparison.OrdinalIgnoreCase);
    }
}
