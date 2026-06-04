namespace Rentix.Catalogo.DataAccess.Entities;

public class CategoriaVehiculoEntity
{
    public int IdCategoria { get; set; }
    public Guid CategoriaGuid { get; set; }
    public string CodigoCategoria { get; set; } = null!;
    public string NombreCategoria { get; set; } = null!;
    public string? DescripcionCategoria { get; set; }
    public string EstadoCategoria { get; set; } = null!;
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
