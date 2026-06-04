namespace Rentix.Reservas.Business.Models.Settings;

public static class BookingIntegrationUrlNormalizer
{
    public static bool TryNormalize(string? rawValue, out string normalized, out string? failureReason)
    {
        normalized = string.Empty;
        failureReason = null;

        if (string.IsNullOrWhiteSpace(rawValue))
        {
            failureReason = "está vacío";
            return false;
        }

        var candidate = rawValue.Trim();
        if (!candidate.Contains("://", StringComparison.Ordinal))
            candidate = IsLocalHostUrl(candidate) ? "http://" + candidate : "https://" + candidate;

        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
        {
            failureReason = "no es una URL absoluta válida";
            return false;
        }

        if (uri.Scheme is not ("http" or "https"))
        {
            failureReason = $"usa un esquema no permitido ({uri.Scheme})";
            return false;
        }

        if (string.IsNullOrWhiteSpace(uri.Host))
        {
            failureReason = "no tiene host";
            return false;
        }

        normalized = uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        return true;
    }

    public static bool IsLocalHostUrl(string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return false;

        if (Uri.TryCreate(rawValue.Trim(), UriKind.Absolute, out var uri))
            return IsLocalHostHost(uri.Host);

        var host = rawValue.Trim().Split('/')[0].Split(':')[0];
        return IsLocalHostHost(host);
    }

    private static bool IsLocalHostHost(string host) =>
        host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
        host.Equals("127.0.0.1", StringComparison.Ordinal) ||
        host.Equals("[::1]", StringComparison.Ordinal);
}
