using MicroservicioAutosApi.Auditing;

namespace MicroservicioAutosApi.Middleware
{
    /// <summary>
    /// Debe ejecutarse después de <see cref="Microsoft.AspNetCore.Builder.AuthApplicationBuilderExtensions.UseAuthentication"/> para tener claims JWT.
    /// </summary>
    public sealed class AuditoriaEjecucionMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditoriaEjecucionMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, AuditoriaEjecucionContext auditoriaContext)
        {
            auditoriaContext.SetFromHttpContext(context);
            await _next(context);
        }
    }
}
