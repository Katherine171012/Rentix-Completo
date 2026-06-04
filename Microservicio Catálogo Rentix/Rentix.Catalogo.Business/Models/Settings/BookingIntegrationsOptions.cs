namespace Rentix.Catalogo.Business.Models.Settings;

public sealed class BookingIntegrationsOptions
{
    public const string SectionName = "BookingIntegrations";

    public string LocalizacionesBaseUrl { get; set; } = string.Empty;

    public int HttpTimeoutSeconds { get; set; } = 120;
}
