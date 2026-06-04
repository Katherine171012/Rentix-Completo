namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.Vehiculo;

public class CrearVehiculoRequest
{
    public string PlacaVehiculo { get; set; } = null!;
    public string? ImagenVehiculo { get; set; }
    public string? CodigoInternoVehiculo { get; set; }
    public int IdMarca { get; set; }
    public int IdCategoria { get; set; }
    public int LocalizacionActual { get; set; }
    public string ModeloVehiculo { get; set; } = null!;
    public short AñoFabricacion { get; set; }
    public string ColorVehiculo { get; set; } = null!;
    public string TipoCombustible { get; set; } = null!;
    public string TipoTransmision { get; set; } = null!;
    public short CapacidadPasajeros { get; set; }
    public short CapacidadMaletas { get; set; }
    public short NumeroPuertas { get; set; }
    public decimal PrecioBaseDia { get; set; }
    public int KilometrajeActual { get; set; }
    public string? ObservacionesGenerales { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string OrigenRegistro { get; set; } = null!;
}
