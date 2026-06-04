namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Rol;

public class ActualizarRolRequest
{
    public int IdRol { get; set; }
    public string NombreRol { get; set; } = null!;
    public string? DescripcionRol { get; set; }
    public string EstadoRol { get; set; } = null!;
    public bool Activo { get; set; }
    public string? ModificadoPorUsuario { get; set; }
}
