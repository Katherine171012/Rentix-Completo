using System.Security.Claims;
using MicroservicioAutosDataAccess.Auditing;

namespace MicroservicioAutosApi.Auditing
{
    /// <summary>
    /// Scoped: usuario e IP de la petición actual para el interceptor de auditoría.
    /// </summary>
    public sealed class AuditoriaEjecucionContext : IAuditoriaEjecucionContext
    {
        public string? UsuarioEjecutor { get; private set; }

        public string? IpOrigen { get; private set; }

        public void SetFromHttpContext(HttpContext httpContext)
        {
            IpOrigen = httpContext.Connection.RemoteIpAddress?.ToString();

            if (httpContext.User?.Identity is { IsAuthenticated: true })
            {
                UsuarioEjecutor = httpContext.User.FindFirst(ClaimTypes.Name)?.Value
                    ?? httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            }
            else
            {
                UsuarioEjecutor = null;
            }
        }
    }
}
