using System;

namespace MicroservicioAutosBusiness.DTOs.Vehiculo
{
    public class BuscarVehiculoDisponibleRequest
    {
        public int LocalizacionOrigen { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int? IdCategoria { get; set; }
    }
}

