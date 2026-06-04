namespace Middleware.Rentix.Interno.Business.DTOs.Reservas;

public class ReservaConductorResponse
{
    public int IdReservaXConductor { get; set; }
    public int RxcIdReserva { get; set; }
    public int RxcIdConductor { get; set; }
    public string? NombreConductor { get; set; }
    public bool RxcEsPrincipal { get; set; }
    public string RxcEstado { get; set; } = null!;
    public DateTime RxcFechaRegistroUtc { get; set; }
}

public class AsignarReservaConductorRequest
{
    public int RxcIdReserva { get; set; }
    public int RxcIdConductor { get; set; }
    public bool RxcEsPrincipal { get; set; }
}
