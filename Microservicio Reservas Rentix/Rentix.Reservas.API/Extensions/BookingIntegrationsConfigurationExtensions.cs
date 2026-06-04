using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Models.Settings;

namespace Rentix.Reservas.API.Extensions;

public static class BookingIntegrationsConfigurationExtensions
{
    public static void LogBookingIntegrationsConfiguration(this IServiceProvider services)
    {
        var logger = services.GetRequiredService<ILoggerFactory>()
            .CreateLogger("BookingIntegrations.Configuration");
        var options = services.GetRequiredService<IOptions<BookingIntegrationsOptions>>().Value;
        var configuration = services.GetRequiredService<IConfiguration>();

        logger.LogInformation(
            "BookingIntegrations cargado (appsettings + variables de entorno). HttpTimeoutSeconds={HttpTimeoutSeconds}",
            options.HttpTimeoutSeconds);

        foreach (var (settingName, value) in GetUrlSettings(options))
        {
            var fromEnv = configuration[settingName];
            var source = string.IsNullOrWhiteSpace(fromEnv) ? "appsettings" : "env";
            var host = TryGetHost(value);
            logger.LogInformation("{Setting}: host={Host}, origen={Source}", settingName, host, source);
        }
    }

    private static IEnumerable<(string SettingName, string Value)> GetUrlSettings(BookingIntegrationsOptions options) =>
    [
        ("BookingIntegrations:CatalogoBaseUrl", options.CatalogoBaseUrl),
        ("BookingIntegrations:ClientesBaseUrl", options.ClientesBaseUrl),
        ("BookingIntegrations:LocalizacionesBaseUrl", options.LocalizacionesBaseUrl),
    ];

    private static string TryGetHost(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return "(vacío)";

        return BookingIntegrationUrlNormalizer.TryNormalize(rawValue, out var normalized, out _)
            ? new Uri(normalized).Host
            : "(inválido)";
    }
}
