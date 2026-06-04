using System;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class ReservaFiltroRequest
    {
        public int? ResIdCliente { get; set; }
        public int? ResIdVehiculo { get; set; }
        public string? ResEstado { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }

        /// <summary>Normalmente lo fija el API para vendedores (no admin).</summary>
        public string? ResCreadoPorUsuario { get; set; }

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}

