namespace Rentix.Localizaciones.DataAccess.Entities;

public class LocalizacionEntity
{
    public int IdLocalizacion { get; set; }
    public Guid LocalizacionGuid { get; set; }
    public string CodigoLocalizacion { get; set; } = null!;
    public string NombreLocalizacion { get; set; } = null!;
    public string DireccionLocalizacion { get; set; } = null!;
    public string TelefonoContacto { get; set; } = null!;
    public string CorreoContacto { get; set; } = null!;
    public string HorarioAtencion { get; set; } = null!;
    public string EstadoLocalizacion { get; set; } = null!;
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
    public string? ZonaHoraria { get; set; }
    public int IdCiudad { get; set; }

    public CiudadEntity Ciudad { get; set; } = null!;
}
