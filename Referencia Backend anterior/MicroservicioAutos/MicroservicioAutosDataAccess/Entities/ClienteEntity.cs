namespace MicroservicioAutosDataAccess.Entities
{
    public class ClienteEntity
    {
        public int IdCliente { get; set; }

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

        public DateTime? CliFechaActivacionUtc { get; set; }

        public DateTime? CliFechaInactivacionUtc { get; set; }

        public DateTime? CliFechaEliminacionUtc { get; set; }

        public bool CliEsEliminado { get; set; }

        public string? CliCreadoPorUsuario { get; set; }

        public DateTime CliFechaRegistroUtc { get; set; }

        public string? CliModificadoPorUsuario { get; set; }

        public DateTime? CliFechaModificacionUtc { get; set; }

        public string? CliModificadoDesde { get; set; }

        public string? CliAccionUltima { get; set; }

        public byte[]? CliRowVersion { get; set; }

        public Guid CliGuid { get; set; }

        // Navegación
        public ICollection<ReservaEntity> Reservas { get; set; } = new List<ReservaEntity>();

        public ICollection<FacturaEntity> Facturas { get; set; } = new List<FacturaEntity>();
    }
}
