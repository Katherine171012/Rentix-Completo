using System;

namespace MicroservicioAutosBusiness.DTOs.Vehiculo
{
    public class CrearVehiculoRequest
    {
        public string PlacaVehiculo { get; set; } = null!;
        public string? ImagenVehiculo { get; set; }

        /// <summary>Opcional; si se omite se genera en servidor (unico).</summary>
        public string? CodigoInternoVehiculo { get; set; }

        public int IdMarca { get; set; }
        public int IdCategoria { get; set; }
        public int LocalizacionActual { get; set; }
        public string ModeloVehiculo { get; set; } = null!;
        public short AñoFabricacion { get; set; }
        public string ColorVehiculo { get; set; } = null!;
        public string TipoCombustible { get; set; } = null!;
        public string TipoTransmision { get; set; } = null!;
        public byte CapacidadPasajeros { get; set; }
        public byte CapacidadMaletas { get; set; }
        public byte NumeroPuertas { get; set; }
        public decimal PrecioBaseDia { get; set; }
        public int KilometrajeActual { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
        public string OrigenRegistro { get; set; } = null!;
    }
}
