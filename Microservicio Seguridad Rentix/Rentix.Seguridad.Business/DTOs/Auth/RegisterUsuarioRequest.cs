namespace Rentix.Seguridad.Business.DTOs.Auth;

/// <summary>Registro de usuario vinculado a un cliente existente en Rentix_ClientesDB (solo referencia id_cliente).</summary>
public class RegisterUsuarioRequest
{
    public int IdCliente { get; set; }
    public string Username { get; set; } = null!;
    public string Correo { get; set; } = null!;
    public string Password { get; set; } = null!;
    /// <summary>Nombre de rol a asignar (por defecto CLIENTE en el servicio si viene vacío).</summary>
    public string? NombreRol { get; set; }
}
