namespace MicroservicioAutosBusiness.DTOs.ReservaExtra
{
    public class AgregarReservaExtraRequest
    {
        public int RxeIdReserva { get; set; }
        public int RxeIdExtra { get; set; }
        public int RxeCantidad { get; set; }
        public decimal RxePrecioPorDia { get; set; }
    }
}

