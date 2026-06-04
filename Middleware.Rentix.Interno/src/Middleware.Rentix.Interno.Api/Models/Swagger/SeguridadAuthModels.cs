namespace Middleware.Rentix.Interno.Api.Models.Swagger;

/// <summary>Contrato igual al MS Seguridad (LoginRequest).</summary>
public sealed class LoginRequestDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>Contrato igual al MS Seguridad (RegisterUsuarioRequest).</summary>
public sealed class RegisterUsuarioRequestDto
{
    public int IdCliente { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? NombreRol { get; set; }
}
