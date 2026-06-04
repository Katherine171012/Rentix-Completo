namespace MicroservicioAutosDataManagement.Models
{
    public class RolDataModel
    {
        public int IdRol { get; set; }
        public Guid RolGuid { get; set; }
        public string NombreRol { get; set; } = null!;
        public string? DescripcionRol { get; set; }
        public string EstadoRol { get; set; } = null!;
        public bool EsEliminado { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaRegistroUtc { get; set; }
        public string CreadoPorUsuario { get; set; } = null!;
        public string? ModificadoPorUsuario { get; set; }
        public DateTime? FechaModificacionUtc { get; set; }
    }
}
