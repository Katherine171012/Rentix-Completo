using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Business.Clients;
using Middleware.Rentix.Interno.Business.Exceptions;
using Middleware.Rentix.Interno.Business.Settings;
using Polly;
using Polly.Extensions.Http;

namespace Middleware.Rentix.Interno.Business.DependencyInjection;

public static class HttpClientExtensions
{
    public static IServiceCollection AddRentixInternoHttpClients(this IServiceCollection services)
    {
        RegisterClient(services, RentixHttpClientNames.Catalogo, o => o.CatalogoBaseUrl);
        RegisterClient(services, RentixHttpClientNames.Localizaciones, o => o.LocalizacionesBaseUrl);
        RegisterClient(services, RentixHttpClientNames.Clientes, o => o.ClientesBaseUrl);
        RegisterClient(services, RentixHttpClientNames.Seguridad, o => o.SeguridadBaseUrl);
        RegisterClient(services, RentixHttpClientNames.Reservas, o => o.ReservasBaseUrl);
        return services;
    }

    private static void RegisterClient(
        IServiceCollection services,
        string name,
        Func<RentixInternoServicesOptions, string> baseUrlSelector)
    {
        services.AddHttpClient(name)
            .ConfigureHttpClient((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<RentixInternoServicesOptions>>().Value;
                var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Rentix.Interno.HttpClient");
                var rawUrl = baseUrlSelector(options);

                if (!RentixServiceUrlNormalizer.TryNormalize(rawUrl, out var baseUrl, out var reason))
                    throw new RentixConfigurationException(
                        $"Configuración inválida para '{name}': {reason}. Revise RentixInternoServices__*BaseUrl.");

                client.BaseAddress = new Uri(baseUrl + "/", UriKind.Absolute);
                client.Timeout = TimeSpan.FromSeconds(Math.Max(5, options.HttpTimeoutSeconds));
                logger.LogDebug("HttpClient {ClientName} -> {BaseAddress}", name, client.BaseAddress);
            })
            .AddPolicyHandler((sp, _) => CreateRetryPolicy(sp));
    }

    private static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy(IServiceProvider sp)
    {
        var options = sp.GetRequiredService<IOptions<RentixInternoServicesOptions>>().Value;
        var retries = Math.Clamp(options.HttpRetryCount, 0, 5);
        var delayMs = Math.Max(50, options.HttpRetryDelayMilliseconds);
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(retries, attempt => TimeSpan.FromMilliseconds(delayMs * attempt));
    }
}
