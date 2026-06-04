namespace Middleware.Rentix.Business.Settings;

/// <summary>
/// Resuelve la URL del canal gRPC (solo authority HTTPS) evitando localhost en producción.
/// </summary>
public static class RentixGrpcAddressResolver
{
    public static bool TryResolve(
        string? configuredAddress,
        string? reservasRestBaseUrl,
        bool isDevelopment,
        out string resolvedAddress,
        out string? note)
    {
        resolvedAddress = string.Empty;
        note = null;

        var configuredIsLocal = !string.IsNullOrWhiteSpace(configuredAddress)
            && RentixServiceUrlNormalizer.IsLocalHost(configuredAddress);

        if (!string.IsNullOrWhiteSpace(configuredAddress)
            && TryToAuthority(configuredAddress, out var authority)
            && (!configuredIsLocal || isDevelopment))
        {
            resolvedAddress = authority;
            return true;
        }

        if (configuredIsLocal && !isDevelopment)
        {
            note =
                "RentixGrpc:ReservasAddress apunta a localhost; se usará RentixServices:ReservasBaseUrl (HTTPS Azure).";
        }

        if (string.IsNullOrWhiteSpace(reservasRestBaseUrl))
            return false;

        if (!RentixServiceUrlNormalizer.TryNormalize(reservasRestBaseUrl, out var normalized, out _))
            return false;

        if (!isDevelopment && RentixServiceUrlNormalizer.IsLocalHost(normalized))
            return false;

        resolvedAddress = normalized;
        return true;
    }

    public static bool TryToAuthority(string raw, out string authority)
    {
        authority = string.Empty;
        if (!Uri.TryCreate(raw.Trim(), UriKind.Absolute, out var uri))
            return false;

        if (!uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            && !uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase))
            return false;

        authority = uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        return !string.IsNullOrWhiteSpace(authority);
    }
}
