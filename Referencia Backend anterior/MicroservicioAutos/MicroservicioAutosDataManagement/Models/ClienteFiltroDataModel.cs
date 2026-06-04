namespace MicroservicioAutosDataManagement.Models
{
    public class ClienteFiltroDataModel
    {
        public string? Parametro { get; set; }

        public string? Nombres { get; set; }
        public string? Apellidos { get; set; }
        public string? NumeroIdentificacion { get; set; }
        public string? CorreoElectronico { get; set; }
        public string? Estado { get; set; }
        public bool? EsPersonaJuridica { get; set; }

        public bool SoloActivos { get; set; }

        public bool InactivosAlFinal { get; set; } = true;

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
