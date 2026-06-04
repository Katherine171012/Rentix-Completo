using System;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class BuscarVehiculosDisponiblesRequest
    {
        public int IdLocalizacion { get; set; }

        public DateTime FechaInicioUtc { get; set; }

        public DateTime FechaFinUtc { get; set; }

        public int? IdCategoriaVehiculo { get; set; }
    }
}
