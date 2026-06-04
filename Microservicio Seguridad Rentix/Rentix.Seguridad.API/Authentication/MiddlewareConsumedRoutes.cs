namespace Rentix.Seguridad.API.Authentication;

/// <summary>
/// Rutas consumidas por Middleware.Rentix.Interno con <c>X-Internal-Service-Key</c>.
/// No incluye <c>/auth</c> (login/register siguen con JWT o AllowAnonymous).
/// </summary>
public static class MiddlewareConsumedRoutes
{
    public static bool IsMatch(PathString path)
    {
        var value = path.Value ?? string.Empty;
        return IsInternoUsuariosRoute(value)
            || IsInternoRolesRoute(value)
            || IsInternoUsuariosRolesRoute(value)
            || IsInternoAuditoriasRoute(value);
    }

    private static bool IsInternoUsuariosRoute(string path) =>
        path.Contains("/interno/usuarios", StringComparison.OrdinalIgnoreCase)
        && !path.Contains("/interno/usuarios-roles", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoRolesRoute(string path) =>
        path.Contains("/interno/roles", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoUsuariosRolesRoute(string path) =>
        path.Contains("/interno/usuarios-roles", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoAuditoriasRoute(string path) =>
        path.Contains("/interno/auditorias", StringComparison.OrdinalIgnoreCase);
}
