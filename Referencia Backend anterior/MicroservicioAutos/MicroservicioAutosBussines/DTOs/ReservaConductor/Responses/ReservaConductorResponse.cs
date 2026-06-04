using System;

namespace MicroservicioAutosBusiness.DTOs.ReservaConductor
{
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
}

