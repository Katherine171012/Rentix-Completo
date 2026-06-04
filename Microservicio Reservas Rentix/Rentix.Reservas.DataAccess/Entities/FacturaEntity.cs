namespace Rentix.Reservas.DataAccess.Entities;

public class FacturaEntity
{
    public int IdFactura { get; set; }
    public Guid GuidFactura { get; set; }
    public int IdCliente { get; set; }
    public DateTime FechaEmision { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
    public string? ObservacionesFactura { get; set; }
    public string? OrigenCanalFactura { get; set; }
    public string Estado { get; set; } = null!;
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificacionIp { get; set; }
    public string ServicioOrigen { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }
    public int IdReserva { get; set; }
    public string NumeroFactura { get; set; } = null!;
}
