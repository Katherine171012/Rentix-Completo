namespace Rentix.Catalogo.DataAccess.Entities;

public class MarcaVehiculoEntity
{
    public int IdMarca { get; set; }
    public Guid MarcaGuid { get; set; }
    public string CodigoMarca { get; set; } = null!;
    public string NombreMarca { get; set; } = null!;
    public string? DescripcionMarca { get; set; }
    public string EstadoMarca { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string OrigenRegistro { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }

    public ICollection<VehiculoEntity> Vehiculos { get; set; } = new List<VehiculoEntity>();
}
