namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auth;

public class RegisterUsuarioRequest
{
    public int IdCliente { get; set; }
    public string Username { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? NombreRol { get; set; }
}
