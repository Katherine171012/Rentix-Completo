namespace Rentix.Seguridad.DataAccess.Entities;

public class UsuarioAppEntity
{
    public int IdUsuario { get; set; }

    /// <summary>Referencia externa a Rentix_ClientesDB (sin FK ni navegación EF).</summary>
    public int IdCliente { get; set; }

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

    public long RowVersion { get; set; }

    public ICollection<UsuarioRolEntity> UsuarioRoles { get; set; } = new List<UsuarioRolEntity>();
}
