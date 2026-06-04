using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Middleware.Rentix.Interno.Business.Settings;

public sealed class RentixInternoServicesOptionsValidator : IValidateOptions<RentixInternoServicesOptions>
{
    private static readonly (string Name, Func<RentixInternoServicesOptions, string> Selector)[] RequiredUrls =
    [
        ("RentixInternoServices:CatalogoBaseUrl", o => o.CatalogoBaseUrl),
        ("RentixInternoServices:LocalizacionesBaseUrl", o => o.LocalizacionesBaseUrl),
        ("RentixInternoServices:ClientesBaseUrl", o => o.ClientesBaseUrl),
        ("RentixInternoServices:SeguridadBaseUrl", o => o.SeguridadBaseUrl),
        ("RentixInternoServices:ReservasBaseUrl", o => o.ReservasBaseUrl),
    ];

    private readonly IHostEnvironment _environment;

    public RentixInternoServicesOptionsValidator(IHostEnvironment environment) => _environment = environment;

    public ValidateOptionsResult Validate(string? name, RentixInternoServicesOptions options)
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
                errors.Add($"{settingName} no puede apuntar a localhost en producción.");
        }

        return errors.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(errors);
    }
}
