using System;

namespace MicroservicioAutosBusiness.DTOs.Factura
{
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
}

