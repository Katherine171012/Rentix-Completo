using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Rentix.Reservas.Business.Models.Settings;

public sealed class BookingIntegrationsOptionsValidator : IValidateOptions<BookingIntegrationsOptions>
{
    private static readonly (string SettingName, Func<BookingIntegrationsOptions, string> Selector)[] RequiredUrls =
    [
        ("BookingIntegrations:CatalogoBaseUrl", o => o.CatalogoBaseUrl),
        ("BookingIntegrations:ClientesBaseUrl", o => o.ClientesBaseUrl),
        ("BookingIntegrations:LocalizacionesBaseUrl", o => o.LocalizacionesBaseUrl),
    ];

    private readonly IHostEnvironment _environment;

    public BookingIntegrationsOptionsValidator(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public ValidateOptionsResult Validate(string? name, BookingIntegrationsOptions options)
    {
        if (_environment.IsDevelopment())
            return ValidateOptionsResult.Success;

        var errors = new List<string>();

        foreach (var (settingName, selector) in RequiredUrls)
        {
            var raw = selector(options);
            if (!BookingIntegrationUrlNormalizer.TryNormalize(raw, out _, out var reason))
                errors.Add($"{settingName} {reason}. Configure la variable de entorno en Azure (doble guion bajo).");
            else if (BookingIntegrationUrlNormalizer.IsLocalHostUrl(raw))
                errors.Add($"{settingName} no puede apuntar a localhost en producción.");
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
