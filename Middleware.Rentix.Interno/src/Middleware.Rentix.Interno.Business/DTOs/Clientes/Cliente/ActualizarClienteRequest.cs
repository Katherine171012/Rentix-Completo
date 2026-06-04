namespace Middleware.Rentix.Interno.Business.DTOs.Clientes.Cliente;

public class ActualizarClienteRequest
{
    public int IdCliente { get; set; }
    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string? RazonSocial { get; set; }
    public string Nombres { get; set; } = null!;
    public string? Apellidos { get; set; }
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string ServicioOrigen { get; set; } = null!;
    public string? ModificacionIp { get; set; }
}
