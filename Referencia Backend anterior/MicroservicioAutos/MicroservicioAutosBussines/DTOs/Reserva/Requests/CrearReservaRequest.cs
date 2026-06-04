using System;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class CrearReservaRequest
    {
        public int ResIdCliente { get; set; }
        public int ResIdVehiculo { get; set; }
        public DateTime ResFechaInicio { get; set; }
        public DateTime ResFechaFin { get; set; }

        /// <summary>Opcional; si no se envía se usa el precio base del vehículo (congelado en la reserva).</summary>
        public decimal? ResPrecioPorDia { get; set; }

        public string? ResObservacion { get; set; }
        public string? ResCreadoPorUsuario { get; set; }
    }
}

