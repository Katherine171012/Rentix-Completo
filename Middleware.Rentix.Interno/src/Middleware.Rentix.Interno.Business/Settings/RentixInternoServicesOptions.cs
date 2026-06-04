namespace Middleware.Rentix.Interno.Business.Settings;

public sealed class RentixInternoServicesOptions
{
    public const string SectionName = "RentixInternoServices";

    public string CatalogoBaseUrl { get; set; } = string.Empty;
    public string LocalizacionesBaseUrl { get; set; } = string.Empty;
    public string ClientesBaseUrl { get; set; } = string.Empty;
    public string SeguridadBaseUrl { get; set; } = string.Empty;
    public string ReservasBaseUrl { get; set; } = string.Empty;

    public string InternalServiceKey { get; set; } = string.Empty;
    public int HttpTimeoutSeconds { get; set; } = 120;
    public int HttpRetryCount { get; set; } = 2;
    public int HttpRetryDelayMilliseconds { get; set; } = 250;
}
