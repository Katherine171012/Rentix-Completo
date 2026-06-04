namespace MicroservicioAutosBusiness.DTOs.ReservaConductor
{
    public class AsignarReservaConductorRequest
    {
        public int RxcIdReserva { get; set; }
        public int RxcIdConductor { get; set; }
        public bool RxcEsPrincipal { get; set; }
    }
}

