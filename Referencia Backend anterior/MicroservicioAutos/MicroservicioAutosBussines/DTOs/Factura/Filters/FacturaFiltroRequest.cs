using System;

namespace MicroservicioAutosBusiness.DTOs.Factura
{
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
}

