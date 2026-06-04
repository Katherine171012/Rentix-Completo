namespace MicroservicioAutosDataAccess.Entities
{
    public class ReservaExtraEntity
    {
        public int IdReservaXExtra { get; set; }

        public int RxeIdReserva { get; set; }

        public int RxeIdExtra { get; set; }

        public int RxeCantidad { get; set; }

        public decimal RxePrecioPorDia { get; set; }

        public decimal RxeTotal { get; set; }

        public string RxeEstado { get; set; } = null!;

        public DateTime RxeFechaRegistroUtc { get; set; }

        // Navegación
        public ReservaEntity Reserva { get; set; } = null!;

        public ExtraEntity Extra { get; set; } = null!;
    }
}
