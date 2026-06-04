namespace Rentix.Reservas.Business.Models.Settings;

public class BookingIntegrationsOptions
{
    public const string SectionName = "BookingIntegrations";

    public string ClientesBaseUrl { get; set; } = string.Empty;
    public string CatalogoBaseUrl { get; set; } = string.Empty;
    public string LocalizacionesBaseUrl { get; set; } = string.Empty;
    public decimal IvaPorcentaje { get; set; } = 15m;

    /// <summary>Tiempo máximo por llamada HTTP a Catálogo/Clientes/Localizaciones (segundos).</summary>
    public int HttpTimeoutSeconds { get; set; } = 300;
}
