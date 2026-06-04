namespace MicroservicioAutosDataAccess.Entities
{
    public class RolEntity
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

        public byte[] RowVersion { get; set; } = null!;

        // Navegación
        public ICollection<UsuarioRolEntity> UsuarioRoles { get; set; } = new List<UsuarioRolEntity>();
    }
}
