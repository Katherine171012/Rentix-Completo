namespace Rentix.Reservas.DataAccess.Entities;

public class ReservaEntity
{
    public int IdReserva { get; set; }
    public Guid GuidReserva { get; set; }
    public string CodigoReserva { get; set; } = null!;
    public int IdCliente { get; set; }
    public int IdVehiculo { get; set; }
    public int IdLocalizacionRecogida { get; set; }
    public int IdLocalizacionDevolucion { get; set; }
    public DateTime FechaReservaUtc { get; set; }
    public DateOnly FechaRecogida { get; set; }
    public TimeOnly HoraRecogida { get; set; }
    public DateOnly FechaDevolucion { get; set; }
    public TimeOnly HoraDevolucion { get; set; }
    public DateTime FechaHoraRecogida { get; set; }
    public DateTime FechaHoraDevolucion { get; set; }
    public short EdadConductorPrincipal { get; set; }
    public int CantidadDiasReserva { get; set; }
    public decimal SubtotalReserva { get; set; }
    public decimal ValorIva { get; set; }
    public decimal TotalReserva { get; set; }
    public string? ObservacionesReserva { get; set; }
    public string OrigenCanalReserva { get; set; } = null!;
    public string EstadoReserva { get; set; } = null!;
    public DateTime? FechaConfirmacionUtc { get; set; }
    public DateTime? FechaCancelacionUtc { get; set; }
    public string? MotivoCancelacion { get; set; }
    public bool EsEliminado { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string? MotivoInhabilitacion { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificacionIp { get; set; }
    public string ServicioOrigen { get; set; } = null!;
    public long RowVersion { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}
