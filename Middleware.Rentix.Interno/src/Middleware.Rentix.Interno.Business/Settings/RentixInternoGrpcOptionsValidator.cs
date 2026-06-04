using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Middleware.Rentix.Interno.Business.Settings;

public sealed class RentixInternoGrpcOptionsValidator : IValidateOptions<RentixInternoGrpcOptions>
{
    private readonly IHostEnvironment _environment;

    public RentixInternoGrpcOptionsValidator(IHostEnvironment environment) => _environment = environment;

    public ValidateOptionsResult Validate(string? name, RentixInternoGrpcOptions options)
    {
        if (_environment.IsDevelopment() || !options.Enabled)
            return ValidateOptionsResult.Success;

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(options.ReservasAddress))
        {
            errors.Add(
                "RentixInternoGrpc:ReservasAddress es obligatorio cuando Enabled=true. " +
                "Use https://...azurewebsites.net o configure RentixInternoServices:ReservasBaseUrl.");
        }
        else if (!Uri.TryCreate(options.ReservasAddress.Trim(), UriKind.Absolute, out var uri))
        {
            errors.Add("RentixInternoGrpc:ReservasAddress debe ser una URL absoluta válida.");
        }
        else
        {
            if (RentixServiceUrlNormalizer.IsLocalHost(uri.ToString()))
                errors.Add("RentixInternoGrpc:ReservasAddress no puede apuntar a localhost en producción.");

            if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
                errors.Add("RentixInternoGrpc:ReservasAddress debe usar HTTPS en Azure App Service.");
        }

        if (options.DeadlineSeconds < 1)
            errors.Add("RentixInternoGrpc:DeadlineSeconds debe ser mayor que 0.");

        var connectTimeout = options.ConnectTimeoutSeconds > 0 ? options.ConnectTimeoutSeconds : 15;
        if (connectTimeout > options.DeadlineSeconds)
            errors.Add("RentixInternoGrpc:ConnectTimeoutSeconds no puede ser mayor que DeadlineSeconds.");

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
