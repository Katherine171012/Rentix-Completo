namespace MicroservicioAutosBusiness.DTOs.Cliente
{
    public class ClienteFiltroRequest
    {
        public string? Parametro { get; set; }

        public string? CliNombres { get; set; }
        public string? CliApellidos { get; set; }
        public string? CliNumeroIdentificacion { get; set; }
        public string? CliCorreoElectronico { get; set; }
        public string? CliEstado { get; set; }
        public bool? CliEsPersonaJuridica { get; set; }

        public bool SoloActivos { get; set; }

        public bool InactivosAlFinal { get; set; } = true;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
