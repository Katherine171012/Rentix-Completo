namespace Rentix.Catalogo.DataAccess.Entities;

public class VehiculoEntity
{
    public int IdVehiculo { get; set; }
    public Guid VehiculoGuid { get; set; }
    public string CodigoInternoVehiculo { get; set; } = null!;
    public string PlacaVehiculo { get; set; } = null!;
    public string ModeloVehiculo { get; set; } = null!;
    public short AnioFabricacion { get; set; }
    public string ColorVehiculo { get; set; } = null!;
    public string TipoCombustible { get; set; } = null!;
    public string TipoTransmision { get; set; } = null!;
    public short CapacidadPasajeros { get; set; }
    public short CapacidadMaletas { get; set; }
    public short NumeroPuertas { get; set; }
    public int LocalizacionActual { get; set; }
    public decimal PrecioBaseDia { get; set; }
    public int KilometrajeActual { get; set; }
    public string? ObservacionesGenerales { get; set; }
    public string? ImagenReferencialUrl { get; set; }
    public string EstadoVehiculo { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public string OrigenRegistro { get; set; } = null!;
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }

    public int IdMarca { get; set; }
    public int IdCategoria { get; set; }

    public MarcaVehiculoEntity? Marca { get; set; }
    public CategoriaVehiculoEntity? Categoria { get; set; }
}
