namespace Rentix.Reservas.DataManagement.Models;

public class ReservaExtraDataModel
{
    public int IdReservaExtra { get; set; }
    public Guid ReservaExtraGuid { get; set; }
    public int IdReserva { get; set; }
    public int IdExtra { get; set; }
    public int Cantidad { get; set; }
    public decimal ValorUnitarioExtra { get; set; }
    public decimal SubtotalExtra { get; set; }
    public string EstadoReservaExtra { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string? CreadoPorUsuario { get; set; }
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }
    public string OrigenRegistro { get; set; } = null!;
}
