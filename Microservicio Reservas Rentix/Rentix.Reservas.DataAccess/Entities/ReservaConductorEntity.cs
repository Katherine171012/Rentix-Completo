namespace Rentix.Reservas.DataAccess.Entities;

public class ReservaConductorEntity
{
    public int IdReservaConductor { get; set; }
    public Guid ReservaConductorGuid { get; set; }
    public int IdReserva { get; set; }
    public int IdConductor { get; set; }
    public string TipoConductor { get; set; } = null!;
    public bool EsPrincipal { get; set; }
    public DateTime FechaAsignacionUtc { get; set; }
    public string EstadoReservaConductor { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }
    public string OrigenRegistro { get; set; } = null!;
}
