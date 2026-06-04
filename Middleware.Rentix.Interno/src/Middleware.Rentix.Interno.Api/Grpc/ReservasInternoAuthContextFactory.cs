using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Rentix.Grpc.ReservasInterno;

namespace Middleware.Rentix.Interno.Api.Grpc;

public static class ReservasInternoAuthContextFactory
{
    public static ReservasInternoAuthContext FromHttpContext(HttpContext? context)
    {
        if (context is null)
            return InternalServiceContext();

        var authorization = context.Request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(authorization))
            return InternalServiceContext();

        var token = authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? authorization["Bearer ".Length..].Trim()
            : authorization.Trim();

        if (string.IsNullOrWhiteSpace(token))
            return InternalServiceContext();

        try
        {
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var usuario = jwt.Claims.FirstOrDefault(c =>
                    c.Type == ClaimTypes.Name || c.Type == JwtRegisteredClaimNames.Sub || c.Type == "unique_name")
                ?.Value ?? "sistema";

            var roles = jwt.Claims
                .Where(c => c.Type == ClaimTypes.Role || c.Type == "role")
                .Select(c => c.Value)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            return new ReservasInternoAuthContext
            {
                Usuario = usuario,
                EsAdmin = roles.Contains("Admin") || roles.Contains("Administrador"),
                EsVendedor = roles.Contains("Vendedor")
            };
        }
        catch
        {
            return InternalServiceContext();
        }
    }

    private static ReservasInternoAuthContext InternalServiceContext() =>
        new()
        {
            Usuario = "Rentix.Middleware",
            EsAdmin = true,
            EsVendedor = true
        };
}
