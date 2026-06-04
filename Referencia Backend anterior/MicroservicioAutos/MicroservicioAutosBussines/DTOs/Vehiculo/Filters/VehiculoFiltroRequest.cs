namespace MicroservicioAutosBusiness.DTOs.Vehiculo
{
    public class VehiculoFiltroRequest
    {
        public string? Parametro { get; set; }

        public string? PlacaVehiculo { get; set; }
        public string? CodigoInternoVehiculo { get; set; }
        public int? IdMarca { get; set; }
        public int? IdCategoria { get; set; }
        public int? LocalizacionActual { get; set; }
        public string? EstadoVehiculo { get; set; }
        public string? TipoCombustible { get; set; }
        public string? TipoTransmision { get; set; }

        public bool SoloActivos { get; set; }

        /// <summary>Solo aplica si <see cref="SoloActivos"/> es false: ordena inactivos al final.</summary>
        public bool InactivosAlFinal { get; set; } = true;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
