using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Middleware.Rentix.Business.Settings;

public sealed class RentixServicesOptionsValidator : IValidateOptions<RentixServicesOptions>
{
    private static readonly (string Name, Func<RentixServicesOptions, string> Selector)[] RequiredUrls =
    [
        ("RentixServices:CatalogoBaseUrl", o => o.CatalogoBaseUrl),
        ("RentixServices:LocalizacionesBaseUrl", o => o.LocalizacionesBaseUrl),
        ("RentixServices:ReservasBaseUrl", o => o.ReservasBaseUrl),
        ("RentixServices:ClientesBaseUrl", o => o.ClientesBaseUrl),
    ];

    private readonly IHostEnvironment _environment;

    public RentixServicesOptionsValidator(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public ValidateOptionsResult Validate(string? name, RentixServicesOptions options)
    {
        if (_environment.IsDevelopment())
            return ValidateOptionsResult.Success;

        var errors = new List<string>();

        foreach (var (settingName, selector) in RequiredUrls)
        {
            var value = selector(options);
            if (!RentixServiceUrlNormalizer.TryNormalize(value, out var normalized, out var reason))
            {
                errors.Add($"{settingName} {reason}. {RentixServiceUrlNormalizer.DescribeForLogs(settingName, value)}");
                continue;
            }

            if (RentixServiceUrlNormalizer.IsLocalHost(normalized))
                errors.Add($"{settingName} no puede apuntar a localhost en producción. Use las URLs HTTPS de Azure App Service.");
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
