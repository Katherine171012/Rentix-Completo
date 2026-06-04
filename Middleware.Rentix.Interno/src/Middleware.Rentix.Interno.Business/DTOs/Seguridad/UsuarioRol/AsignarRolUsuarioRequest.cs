namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.UsuarioRol;

public class AsignarRolUsuarioRequest
{
    public int IdUsuario { get; set; }
    public int IdRol { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
}
