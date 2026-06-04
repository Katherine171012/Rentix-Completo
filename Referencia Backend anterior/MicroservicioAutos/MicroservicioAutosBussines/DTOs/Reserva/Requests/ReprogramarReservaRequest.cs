using System;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class ReprogramarReservaRequest
    {
        public DateTime ResFechaInicio { get; set; }
        public DateTime ResFechaFin { get; set; }
        public string? ResObservacion { get; set; }
        public string? ResModificadoPorUsuario { get; set; }
    }
}
