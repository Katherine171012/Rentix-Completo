namespace Rentix.Localizaciones.DataAccess.Entities;

public class CiudadEntity
{
    public int IdCiudad { get; set; }
    public int IdPais { get; set; }
    public Guid CiudadGuid { get; set; }
    public string NombreCiudad { get; set; } = null!;
    public string EstadoCiudad { get; set; } = null!;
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

    public PaisEntity Pais { get; set; } = null!;
    public ICollection<LocalizacionEntity> Localizaciones { get; set; } = new List<LocalizacionEntity>();
}
