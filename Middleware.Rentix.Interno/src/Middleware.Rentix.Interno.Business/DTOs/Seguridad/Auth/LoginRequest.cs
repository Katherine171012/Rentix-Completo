namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auth;

public class LoginRequest
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
}
