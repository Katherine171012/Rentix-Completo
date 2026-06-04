namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auth;

public class RegisterUsuarioResponse
{
    public int IdUsuario { get; set; }
    public int IdCliente { get; set; }
    public string Username { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string? Token { get; set; }
    public DateTime? ExpirationUtc { get; set; }
    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
}
