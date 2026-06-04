namespace MicroservicioAutosBusiness.DTOs.Factura
{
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
}

