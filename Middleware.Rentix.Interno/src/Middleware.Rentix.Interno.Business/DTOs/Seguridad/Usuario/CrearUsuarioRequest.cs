namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Usuario;

public class CrearUsuarioRequest
{
    public int IdCliente { get; set; }
    public string Username { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string CreadoPorUsuario { get; set; } = null!;
}
