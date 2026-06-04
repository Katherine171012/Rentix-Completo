using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Exceptions;
using Middleware.Rentix.Business.Settings;
using Polly;
using Polly.Extensions.Http;

namespace Middleware.Rentix.Business.DependencyInjection;

public static class HttpClientExtensions
{
    public static IServiceCollection AddRentixHttpClients(this IServiceCollection services)
    {
        services.AddHttpClient(RentixHttpClientNames.Catalogo)
            .ConfigureRentixClient(RentixHttpClientNames.Catalogo, o => o.CatalogoBaseUrl)
            .AddPolicyHandler((sp, _) => CreateRetryPolicy(sp));

        services.AddHttpClient(RentixHttpClientNames.Localizaciones)
            .ConfigureRentixClient(RentixHttpClientNames.Localizaciones, o => o.LocalizacionesBaseUrl)
            .AddPolicyHandler((sp, _) => CreateRetryPolicy(sp));

        services.AddHttpClient(RentixHttpClientNames.Reservas)
            .ConfigureRentixClient(RentixHttpClientNames.Reservas, o => o.ReservasBaseUrl)
            .AddPolicyHandler((sp, _) => CreateRetryPolicy(sp));

        services.AddHttpClient(RentixHttpClientNames.Clientes)
            .ConfigureRentixClient(RentixHttpClientNames.Clientes, o => o.ClientesBaseUrl)
            .AddPolicyHandler((sp, _) => CreateRetryPolicy(sp));

        return services;
    }

    private static IHttpClientBuilder ConfigureRentixClient(
        this IHttpClientBuilder builder,
        string name,
        Func<RentixServicesOptions, string> baseUrlSelector)
    {
        return builder.ConfigureHttpClient((sp, client) =>
        {
            var options = sp.GetRequiredService<IOptions<RentixServicesOptions>>().Value;
            var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("Rentix.HttpClient");
            var rawUrl = baseUrlSelector(options);

            if (!RentixServiceUrlNormalizer.TryNormalize(rawUrl, out var baseUrl, out var reason))
            {
                var diagnostic = RentixServiceUrlNormalizer.DescribeForLogs(name, rawUrl);
                logger.LogError(
                    "HttpClient {ClientName}: URL base inválida ({Reason}). {Diagnostic}",
                    name,
                    reason,
                    diagnostic);
                throw new RentixConfigurationException(
                    $"Configuración inválida para el cliente HTTP '{name}': {reason}. Revise App Settings (RentixServices__*BaseUrl).");
            }

            client.BaseAddress = new Uri(baseUrl + "/", UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(Math.Max(5, options.HttpTimeoutSeconds));

            logger.LogDebug("HttpClient {ClientName} BaseAddress={BaseAddress}", name, client.BaseAddress);
        });
    }

    private static IAsyncPolicy<HttpResponseMessage> CreateRetryPolicy(IServiceProvider sp)
    {
        var options = sp.GetRequiredService<IOptions<RentixServicesOptions>>().Value;
        var retries = Math.Clamp(options.HttpRetryCount, 0, 5);
        var delayMs = Math.Max(50, options.HttpRetryDelayMilliseconds);

        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                retries,
                attempt => TimeSpan.FromMilliseconds(delayMs * attempt));
    }
}
