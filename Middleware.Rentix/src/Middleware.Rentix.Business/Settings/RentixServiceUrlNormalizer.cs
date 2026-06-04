namespace Middleware.Rentix.Business.Settings;

/// <summary>
/// Normaliza y valida URLs de microservicios leídas desde IConfiguration / variables de entorno.
/// </summary>
public static class RentixServiceUrlNormalizer
{
    public static bool TryNormalize(string? rawValue, out string normalized, out string? failureReason)
    {
        normalized = string.Empty;
        failureReason = null;

        if (string.IsNullOrWhiteSpace(rawValue))
        {
            failureReason = "valor vacío o solo espacios en blanco";
            return false;
        }

        var candidate = Sanitize(rawValue);

        if (!HasScheme(candidate))
        {
            candidate = IsLocalHost(candidate)
                ? "http://" + candidate
                : "https://" + candidate;
        }

        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
        {
            failureReason = "no es una URI absoluta válida";
            return false;
        }

        if (uri.Scheme is not ("http" or "https"))
        {
            failureReason = $"esquema no permitido: {uri.Scheme}";
            return false;
        }

        if (string.IsNullOrWhiteSpace(uri.Host))
        {
            failureReason = "falta el host";
            return false;
        }

        normalized = uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        return true;
    }

    public static string DescribeForLogs(string settingName, string? rawValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
            return $"{settingName}: (vacío)";

        var sanitized = Sanitize(rawValue);
        if (TryNormalize(rawValue, out var normalized, out _))
            return $"{settingName}: host={new Uri(normalized).Host}, length={sanitized.Length}";

        return $"{settingName}: inválido, length={sanitized.Length}, preview='{Truncate(sanitized, 80)}'";
    }

    private static string Sanitize(string value)
    {
        var trimmed = value.Trim();

        if (trimmed.Length >= 2 &&
            ((trimmed[0] == '"' && trimmed[^1] == '"') ||
             (trimmed[0] == '\'' && trimmed[^1] == '\'')))
        {
            trimmed = trimmed[1..^1].Trim();
        }

        return trimmed;
    }

    private static bool HasScheme(string value) =>
        value.Contains("://", StringComparison.Ordinal);

    public static bool IsLocalHost(string value)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var uri))
            return IsLocalHostHost(uri.Host);

        return value.StartsWith("localhost", StringComparison.OrdinalIgnoreCase) ||
               value.StartsWith("127.0.0.1", StringComparison.Ordinal) ||
               value.StartsWith("[::1]", StringComparison.Ordinal);
    }

    private static bool IsLocalHostHost(string host) =>
        host.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
        host.Equals("127.0.0.1", StringComparison.Ordinal) ||
        host.Equals("[::1]", StringComparison.Ordinal);

    private static string Truncate(string value, int maxLength) =>
        value.Length <= maxLength ? value : value[..maxLength] + "…";
}
