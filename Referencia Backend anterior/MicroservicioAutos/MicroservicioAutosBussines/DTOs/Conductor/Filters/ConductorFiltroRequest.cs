namespace MicroservicioAutosBusiness.DTOs.Conductor
{
    public class ConductorFiltroRequest
    {
        public string? Parametro { get; set; }

        public string? Nombre { get; set; }

        public string? TipoIdentificacion { get; set; }

        public string? NumeroIdentificacion { get; set; }

        public string? NumeroLicencia { get; set; }

        public string? EstadoConductor { get; set; }

        public bool SoloActivos { get; set; }

        public bool InactivosAlFinal { get; set; } = true;

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}
