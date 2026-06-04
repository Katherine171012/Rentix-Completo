using System;

namespace MicroservicioAutosBusiness.DTOs.Vehiculo
{
    public class VerificarDisponibilidadVehiculoRequest
    {
        public int IdVehiculo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
    }
}

