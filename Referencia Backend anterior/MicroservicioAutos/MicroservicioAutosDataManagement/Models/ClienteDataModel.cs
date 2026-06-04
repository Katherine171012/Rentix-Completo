namespace MicroservicioAutosDataManagement.Models
{
    public class ClienteDataModel
    {
        public int IdCliente { get; set; }
        public Guid CliGuid { get; set; }
        public string CliNombres { get; set; } = null!;
        public string CliApellidos { get; set; } = null!;
        public string? CliRazonSocial { get; set; }
        public string CliTipoIdentificacion { get; set; } = null!;
        public string CliNumeroIdentificacion { get; set; } = null!;
        public string CliCorreoElectronico { get; set; } = null!;
        public string CliTelefono { get; set; } = null!;
        public string? CliDireccion { get; set; }
        public bool CliEsPersonaJuridica { get; set; }
        public string CliEstado { get; set; } = null!;
        public bool CliEsEliminado { get; set; }
        public DateTime CliFechaRegistroUtc { get; set; }
        public string? CliCreadoPorUsuario { get; set; }
        public string? CliModificadoPorUsuario { get; set; }
        public DateTime? CliFechaModificacionUtc { get; set; }
        public string? CliModificadoDesde { get; set; }
        public string? CliAccionUltima { get; set; }
    }
}
