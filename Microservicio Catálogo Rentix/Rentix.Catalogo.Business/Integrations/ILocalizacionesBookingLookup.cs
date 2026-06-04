namespace Rentix.Catalogo.Business.Integrations;

public interface ILocalizacionesBookingLookup
{
    Task<LocalizacionBookingSnapshot?> ObtenerPorIdAsync(int idLocalizacion, CancellationToken cancellationToken = default);
}

public sealed class LocalizacionBookingSnapshot
{
    public int IdLocalizacion { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string Direccion { get; init; } = string.Empty;
}
