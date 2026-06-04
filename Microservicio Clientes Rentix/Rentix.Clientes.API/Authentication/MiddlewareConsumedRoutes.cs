namespace Rentix.Clientes.API.Authentication;

/// <summary>
/// Rutas consumidas por Middleware.Rentix.Interno con <c>X-Internal-Service-Key</c>.
/// Incluye todo el árbol V1 interno de clientes y conductores (consulta, buscar, CRUD, etc.).
/// </summary>
public static class MiddlewareConsumedRoutes
{
    public static bool IsMatch(PathString path)
    {
        var value = path.Value ?? string.Empty;
        return IsInternoClientesRoute(value) || IsInternoConductoresRoute(value);
    }

    private static bool IsInternoClientesRoute(string path) =>
        path.Contains("/interno/clientes", StringComparison.OrdinalIgnoreCase);

    private static bool IsInternoConductoresRoute(string path) =>
        path.Contains("/interno/conductores", StringComparison.OrdinalIgnoreCase);
}
