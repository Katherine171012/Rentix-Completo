using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Middleware.Rentix.Business.Settings;

public sealed class RentixGrpcOptionsValidator : IValidateOptions<RentixGrpcOptions>
{
    private readonly IHostEnvironment _environment;

    public RentixGrpcOptionsValidator(IHostEnvironment environment)
    {
        _environment = environment;
    }

    public ValidateOptionsResult Validate(string? name, RentixGrpcOptions options)
    {
        // Validación en tiempo de uso (IOptions), no en arranque — evita HTTP 500.30 en Azure.
        if (_environment.IsDevelopment() || !options.Enabled)
            return ValidateOptionsResult.Success;

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ReservasAddress))
        {
            errors.Add(
                "RentixGrpc:ReservasAddress es obligatorio cuando Enabled=true. " +
                "Use https://...azurewebsites.net o configure RentixServices:ReservasBaseUrl.");
        }
        else if (!Uri.TryCreate(options.ReservasAddress.Trim(), UriKind.Absolute, out var uri))
        {
            errors.Add("RentixGrpc:ReservasAddress debe ser una URL absoluta válida.");
        }
        else
        {
            if (RentixServiceUrlNormalizer.IsLocalHost(uri.ToString()))
                errors.Add("RentixGrpc:ReservasAddress no puede apuntar a localhost en producción.");

            if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                errors.Add("RentixGrpc:ReservasAddress debe usar HTTPS en Azure App Service.");
        }

        if (options.DeadlineSeconds < 1)
            errors.Add("RentixGrpc:DeadlineSeconds debe ser mayor que 0.");

        var connectTimeout = options.ConnectTimeoutSeconds > 0 ? options.ConnectTimeoutSeconds : 15;
        if (connectTimeout > options.DeadlineSeconds)
            errors.Add("RentixGrpc:ConnectTimeoutSeconds no puede ser mayor que DeadlineSeconds.");

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
