namespace MicroservicioAutosDataManagement.Models
{
    public class ConductorDataModel
    {
        public int IdConductor { get; set; }
        public Guid ConductorGuid { get; set; }
        public string CodigoConductor { get; set; } = null!;
        public string TipoIdentificacion { get; set; } = null!;
        public string NumeroIdentificacion { get; set; } = null!;
        public string ConNombre1 { get; set; } = null!;
        public string? ConNombre2 { get; set; }
        public string ConApellido1 { get; set; } = null!;
        public string? ConApellido2 { get; set; }
        public string NumeroLicencia { get; set; } = null!;
        public DateOnly FechaVencimientoLicencia { get; set; }
        public byte EdadConductor { get; set; }
        public string ConTelefono { get; set; } = null!;
        public string ConCorreo { get; set; } = null!;
        public string EstadoConductor { get; set; } = null!;
        public bool EsEliminado { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
        public string? ModificadoPorUsuario { get; set; }
        public DateTime? FechaModificacionUtc { get; set; }
        public string OrigenRegistro { get; set; } = null!;
    }
}
