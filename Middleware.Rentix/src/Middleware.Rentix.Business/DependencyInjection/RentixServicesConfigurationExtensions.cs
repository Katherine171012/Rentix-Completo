using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Business.DependencyInjection;

public static class RentixServicesConfigurationExtensions
{
    public static IServiceCollection AddRentixServicesOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<RentixServicesOptions>()
            .Bind(configuration.GetSection(RentixServicesOptions.SectionName))
            .PostConfigure(options => NormalizeRentixServiceUrls(options, configuration))
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<RentixServicesOptions>, RentixServicesOptionsValidator>();
        return services;
    }

    public static void LogRentixServicesConfiguration(this IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("RentixServices.Configuration");
        var options = services.GetRequiredService<IOptions<RentixServicesOptions>>().Value;
        var configuration = services.GetRequiredService<IConfiguration>();

        logger.LogInformation(
            "RentixServices cargado. Origen: appsettings + variables de entorno (doble guion bajo en Azure).");

        foreach (var (settingName, value) in GetUrlSettings(options))
        {
            var fromEnv = configuration[settingName];
            var source = string.IsNullOrWhiteSpace(fromEnv) ? "appsettings" : "env/appsettings";
            logger.LogInformation(
                "{Description} (origen: {Source})",
                RentixServiceUrlNormalizer.DescribeForLogs(settingName, value),
                source);
        }

        var keyConfigured = !string.IsNullOrWhiteSpace(options.InternalServiceKey);
        logger.LogInformation(
            "InternalServiceKey: {Estado}",
            keyConfigured ? "configurada" : "no configurada");
    }

    private static void NormalizeRentixServiceUrls(RentixServicesOptions options, IConfiguration configuration)
    {
        options.CatalogoBaseUrl = NormalizeRequired(nameof(options.CatalogoBaseUrl), options.CatalogoBaseUrl);
        options.LocalizacionesBaseUrl = NormalizeRequired(nameof(options.LocalizacionesBaseUrl), options.LocalizacionesBaseUrl);
        options.ReservasBaseUrl = NormalizeRequired(nameof(options.ReservasBaseUrl), options.ReservasBaseUrl);
        options.ClientesBaseUrl = NormalizeRequired(nameof(options.ClientesBaseUrl), options.ClientesBaseUrl);

        if (!string.IsNullOrWhiteSpace(options.SeguridadBaseUrl) &&
            RentixServiceUrlNormalizer.TryNormalize(options.SeguridadBaseUrl, out var seguridad, out _))
        {
            options.SeguridadBaseUrl = seguridad;
        }

        if (string.IsNullOrWhiteSpace(options.InternalServiceKey))
            options.InternalServiceKey = configuration[InternalServiceAuthConstants.ConfigurationKey] ?? string.Empty;
    }

    private static string NormalizeRequired(string propertyName, string rawValue)
    {
        if (!RentixServiceUrlNormalizer.TryNormalize(rawValue, out var normalized, out var reason))
            return rawValue;

        return normalized;
    }

    private static IEnumerable<(string SettingName, string Value)> GetUrlSettings(RentixServicesOptions options) =>
    [
        ("RentixServices:CatalogoBaseUrl", options.CatalogoBaseUrl),
        ("RentixServices:LocalizacionesBaseUrl", options.LocalizacionesBaseUrl),
        ("RentixServices:ReservasBaseUrl", options.ReservasBaseUrl),
        ("RentixServices:ClientesBaseUrl", options.ClientesBaseUrl),
    ];
}
