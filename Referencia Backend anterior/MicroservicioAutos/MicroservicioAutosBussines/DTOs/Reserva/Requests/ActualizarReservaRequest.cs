using System;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class ActualizarReservaRequest
    {
        public int IdReserva { get; set; }
        public DateTime ResFechaInicio { get; set; }
        public DateTime ResFechaFin { get; set; }
        public decimal ResPrecioPorDia { get; set; }
        /// <summary>PEN, CON o CAN (misma convención que <see cref="MicroservicioAutosDataAccess.Constants.ReservaEstados"/>).</summary>
        public string ResEstado { get; set; } = null!;
        public string? ResObservacion { get; set; }
        public string? ResModificadoPorUsuario { get; set; }
        public string? ResModificadoDesde { get; set; }
    }
}

