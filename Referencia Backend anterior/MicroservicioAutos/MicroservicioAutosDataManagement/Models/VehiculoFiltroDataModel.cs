namespace MicroservicioAutosDataManagement.Models
{
    public class VehiculoFiltroDataModel
    {
        /// <summary>Búsqueda en modelo, placa, código interno y color.</summary>
        public string? Parametro { get; set; }

        public string? PlacaVehiculo { get; set; }
        public string? CodigoInternoVehiculo { get; set; }
        public int? IdMarca { get; set; }
        public int? IdCategoria { get; set; }
        public int? LocalizacionActual { get; set; }
        public string? EstadoVehiculo { get; set; }
        public string? TipoCombustible { get; set; }
        public string? TipoTransmision { get; set; }

        /// <summary>Solo vehículos no inactivos (INA).</summary>
        public bool SoloActivos { get; set; }

        /// <summary>En listados mixtos, INA al final (por defecto en administración).</summary>
        public bool InactivosAlFinal { get; set; } = true;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
