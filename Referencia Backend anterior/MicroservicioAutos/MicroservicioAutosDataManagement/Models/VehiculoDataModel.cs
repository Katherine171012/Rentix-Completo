namespace MicroservicioAutosDataManagement.Models
{
    public class VehiculoDataModel
    {
        public int IdVehiculo { get; set; }
        public Guid VehiculoGuid { get; set; }
        public string CodigoInternoVehiculo { get; set; } = null!;
        public string PlacaVehiculo { get; set; } = null!;
        public string? ImagenVehiculo { get; set; }
        public int IdMarca { get; set; }
        public string? NombreMarca { get; set; }
        public int IdCategoria { get; set; }
        public string? NombreCategoria { get; set; }
        public int LocalizacionActual { get; set; }
        public string? NombreLocalizacion { get; set; }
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
        public string EstadoVehiculo { get; set; } = null!;
        public bool EsEliminado { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
        public string OrigenRegistro { get; set; } = null!;
    }
}
