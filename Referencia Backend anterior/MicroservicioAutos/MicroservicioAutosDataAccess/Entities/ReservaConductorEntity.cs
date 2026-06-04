namespace MicroservicioAutosDataAccess.Entities
{
    public class ReservaConductorEntity
    {
        public int IdReservaXConductor { get; set; }

        public int RxcIdReserva { get; set; }

        public int RxcIdConductor { get; set; }

        public bool RxcEsPrincipal { get; set; }

        public string RxcEstado { get; set; } = null!;

        public DateTime RxcFechaRegistroUtc { get; set; }

        // Navegación
        public ReservaEntity Reserva { get; set; } = null!;

        public ConductorEntity Conductor { get; set; } = null!;
    }
}
