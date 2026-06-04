namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.Vehiculo;

public class VehiculoResponse
{
    public int IdVehiculo { get; set; }
    public Guid VehiculoGuid { get; set; }
    public string CodigoInternoVehiculo { get; set; } = null!;
    public string PlacaVehiculo { get; set; } = null!;
    public string? ImagenVehiculo { get; set; }
    public int IdMarca { get; set; }
    public string? NombreMarca { get; set; }
    public int IdCategoria { get; set; }
    public string? NombreCategoria { get; set; }
    public string? CodigoCategoria { get; set; }
    public int LocalizacionActual { get; set; }
    public string? NombreLocalizacion { get; set; }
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
    public string EstadoVehiculo { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
}
