using MicroservicioAutosBusiness.DTOs.Vehiculo;

namespace MicroservicioAutosBusiness.DTOs.Reserva
{
    public class VehiculoDisponibleCommerceItemResponse
    {
        public VehiculoResponse Vehiculo { get; set; } = null!;

        public int DiasAlquiler { get; set; }

        public string ZonaHorariaLocalizacion { get; set; } = null!;

        public decimal PrecioPorDiaCongelado { get; set; }

        public decimal SubtotalEstimadoVehiculo { get; set; }
    }
}
