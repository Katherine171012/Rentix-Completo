namespace Rentix.Localizaciones.DataAccess.Entities;

public class PaisEntity
{
    public int IdPais { get; set; }
    public Guid PaisGuid { get; set; }
    public string NombrePais { get; set; } = null!;
    public string EstadoPais { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public long RowVersion { get; set; }
    public string OrigenRegistro { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }

    public ICollection<CiudadEntity> Ciudades { get; set; } = new List<CiudadEntity>();
}
