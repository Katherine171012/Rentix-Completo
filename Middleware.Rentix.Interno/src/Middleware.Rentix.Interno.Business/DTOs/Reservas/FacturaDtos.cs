namespace Middleware.Rentix.Interno.Business.DTOs.Reservas;

public class FacturaResponse
{
    public int IdFactura { get; set; }
    public Guid FacGuid { get; set; }
    public int FacIdReserva { get; set; }
    public int FacIdCliente { get; set; }
    public string FacNumero { get; set; } = null!;
    public DateTime FacFechaEmisionUtc { get; set; }
    public decimal FacSubtotal { get; set; }
    public decimal FacImpuesto { get; set; }
    public decimal FacTotal { get; set; }
    public string FacEstado { get; set; } = null!;
    public DateTime FacFechaRegistroUtc { get; set; }
}

public class GenerarFacturaRequest
{
    public int FacIdReserva { get; set; }
    public int FacIdCliente { get; set; }
    public string FacNumero { get; set; } = null!;
    public decimal FacSubtotal { get; set; }
    public decimal FacImpuesto { get; set; }
    public decimal FacTotal { get; set; }
    public string FacEstado { get; set; } = null!;
    public string? FacCreadoPorUsuario { get; set; }
}

public class FacturaFiltroRequest
{
    public int? FacIdCliente { get; set; }
    public string? FacNumero { get; set; }
    public string? FacEstado { get; set; }
    public int? FacIdReserva { get; set; }
    public DateTime? FacFechaDesde { get; set; }
    public DateTime? FacFechaHasta { get; set; }
    public string? FacCreadoPorUsuario { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
