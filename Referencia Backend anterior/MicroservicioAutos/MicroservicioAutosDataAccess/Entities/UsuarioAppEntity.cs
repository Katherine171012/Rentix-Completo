namespace MicroservicioAutosDataAccess.Entities
{
    public class UsuarioAppEntity
    {
        public int IdUsuario { get; set; }

        /// <summary>Cliente de ecommerce vinculado (un usuario cliente por cliente).</summary>
        public int? IdCliente { get; set; }

        public Guid UsuarioGuid { get; set; }

        public string Username { get; set; } = null!;

        public string Correo { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string PasswordSalt { get; set; } = null!;

        public string EstadoUsuario { get; set; } = null!;

        public bool EsEliminado { get; set; }

        public bool Activo { get; set; }

        public DateTime FechaRegistroUtc { get; set; }

        public string CreadoPorUsuario { get; set; } = null!;

        public string? ModificadoPorUsuario { get; set; }

        public DateTime? FechaModificacionUtc { get; set; }

        public byte[] RowVersion { get; set; } = null!;

        // Navegación
        public ClienteEntity? Cliente { get; set; }

        public ICollection<UsuarioRolEntity> UsuarioRoles { get; set; } = new List<UsuarioRolEntity>();
    }
}
