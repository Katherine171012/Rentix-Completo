namespace MicroservicioAutosDataManagement.Models
{
    public class UsuarioDataModel
    {
        public int IdUsuario { get; set; }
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
    }
}
