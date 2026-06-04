namespace Middleware.Rentix.Interno.Business.DTOs.Reservas;

public class ReservaExtraResponse
{
    public int IdReservaXExtra { get; set; }
    public int RxeIdReserva { get; set; }
    public int RxeIdExtra { get; set; }
    public string? NombreExtra { get; set; }
    public int RxeCantidad { get; set; }
    public decimal RxePrecioPorDia { get; set; }
    public decimal RxeTotal { get; set; }
    public string RxeEstado { get; set; } = null!;
    public DateTime RxeFechaRegistroUtc { get; set; }
}

public class AgregarReservaExtraRequest
{
    public int RxeIdReserva { get; set; }
    public int RxeIdExtra { get; set; }
    public int RxeCantidad { get; set; }
    public decimal RxePrecioPorDia { get; set; }
}
