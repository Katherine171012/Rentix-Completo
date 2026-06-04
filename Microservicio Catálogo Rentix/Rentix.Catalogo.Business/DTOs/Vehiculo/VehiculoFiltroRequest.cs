namespace Rentix.Catalogo.Business.DTOs.Vehiculo;

public class VehiculoFiltroRequest
{
    public string? Parametro { get; set; }
    public string? PlacaVehiculo { get; set; }
    public string? CodigoInternoVehiculo { get; set; }
    public int? IdMarca { get; set; }
    public int? IdCategoria { get; set; }
    public int? LocalizacionActual { get; set; }
    public string? EstadoVehiculo { get; set; }
    public string? TipoCombustible { get; set; }
    public string? TipoTransmision { get; set; }
    public bool SoloActivos { get; set; }
    public bool InactivosAlFinal { get; set; } = true;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    /// <summary>Valores del contrato Booking: <c>precio_asc</c> (default) o <c>precio_desc</c>.</summary>
    public string? SortPrecio { get; set; }
}
