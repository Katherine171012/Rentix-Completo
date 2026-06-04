using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Rentix.Localizaciones.API.Constants;

namespace Rentix.Localizaciones.API.Authentication;

public sealed class InternalServiceAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly string? _configuredKey;

    public InternalServiceAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IConfiguration configuration)
        : base(options, logger, encoder)
    {
        _configuredKey = configuration[InternalServiceAuthConstants.ConfigurationKey];
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!MiddlewareConsumedRoutes.IsMatch(Request.Path))
            return Task.FromResult(AuthenticateResult.NoResult());

        if (string.IsNullOrEmpty(_configuredKey))
            return Task.FromResult(AuthenticateResult.Fail("InternalServiceKey no configurada."));

        if (!Request.Headers.TryGetValue(InternalServiceAuthConstants.HeaderName, out var values))
            return Task.FromResult(AuthenticateResult.Fail("Falta X-Internal-Service-Key."));

        var provided = values.FirstOrDefault();
        if (!KeyMatches(provided, _configuredKey))
            return Task.FromResult(AuthenticateResult.Fail("X-Internal-Service-Key inválida."));

        var identity = new ClaimsIdentity(Scheme.Name);
        identity.AddClaim(new Claim(ClaimTypes.Name, "Rentix.Middleware"));
        identity.AddClaim(new Claim(ClaimTypes.Role, RolesAplicacion.Admin));
        identity.AddClaim(new Claim(ClaimTypes.Role, RolesAplicacion.AdminLegacy));
        identity.AddClaim(new Claim(ClaimTypes.Role, RolesAplicacion.Vendedor));
        identity.AddClaim(new Claim(ClaimTypes.Role, RolesAplicacion.Cliente));

        var principal = new ClaimsPrincipal(identity);
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
    }

    private static bool KeyMatches(string? provided, string expected)
    {
        if (string.IsNullOrEmpty(provided))
            return false;

        var providedBytes = Encoding.UTF8.GetBytes(provided);
        var expectedBytes = Encoding.UTF8.GetBytes(expected);
        return providedBytes.Length == expectedBytes.Length
            && CryptographicOperations.FixedTimeEquals(providedBytes, expectedBytes);
    }
}
