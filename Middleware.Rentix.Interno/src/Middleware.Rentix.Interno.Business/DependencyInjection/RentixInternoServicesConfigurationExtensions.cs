using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Business.Settings;

namespace Middleware.Rentix.Interno.Business.DependencyInjection;

public static class RentixInternoServicesConfigurationExtensions
{
    public static IServiceCollection AddRentixInternoServicesOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<RentixInternoServicesOptions>()
            .Bind(configuration.GetSection(RentixInternoServicesOptions.SectionName))
            .PostConfigure(options => Normalize(options, configuration))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<RentixInternoServicesOptions>, RentixInternoServicesOptionsValidator>();
        return services;
    }

    public static void LogRentixInternoServicesConfiguration(this IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("RentixInternoServices.Configuration");
        var options = services.GetRequiredService<IOptions<RentixInternoServicesOptions>>().Value;

        foreach (var (name, value) in new[]
        {
            ("RentixInternoServices:CatalogoBaseUrl", options.CatalogoBaseUrl),
            ("RentixInternoServices:LocalizacionesBaseUrl", options.LocalizacionesBaseUrl),
            ("RentixInternoServices:ClientesBaseUrl", options.ClientesBaseUrl),
            ("RentixInternoServices:SeguridadBaseUrl", options.SeguridadBaseUrl),
            ("RentixInternoServices:ReservasBaseUrl", options.ReservasBaseUrl),
        })
        {
            logger.LogInformation("{Description}", RentixServiceUrlNormalizer.DescribeForLogs(name, value));
        }

        logger.LogInformation(
            "InternalServiceKey: {Estado}",
            string.IsNullOrWhiteSpace(options.InternalServiceKey) ? "no configurada" : "configurada");
    }

    private static void Normalize(RentixInternoServicesOptions options, IConfiguration configuration)
    {
        options.CatalogoBaseUrl = NormalizeUrl(options.CatalogoBaseUrl);
        options.LocalizacionesBaseUrl = NormalizeUrl(options.LocalizacionesBaseUrl);
        options.ClientesBaseUrl = NormalizeUrl(options.ClientesBaseUrl);
        options.SeguridadBaseUrl = NormalizeUrl(options.SeguridadBaseUrl);
        options.ReservasBaseUrl = NormalizeUrl(options.ReservasBaseUrl);

        if (string.IsNullOrWhiteSpace(options.InternalServiceKey))
            options.InternalServiceKey = configuration[InternalServiceAuthConstants.ConfigurationKey] ?? string.Empty;
    }

    private static string NormalizeUrl(string raw) =>
        RentixServiceUrlNormalizer.TryNormalize(raw, out var normalized, out _) ? normalized : raw;
}
