namespace Rentix.Clientes.DataAccess.Entities;

public class ClienteEntity
{
    public int IdCliente { get; set; }
    public Guid ClienteGuid { get; set; }
    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string? RazonSocial { get; set; }
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public string Nombres { get; set; } = null!;
    public string? Apellidos { get; set; }
    public string Correo { get; set; } = null!;
    public string Telefono { get; set; } = null!;
    public string Direccion { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public string? ModificacionIp { get; set; }
    public string ServicioOrigen { get; set; } = null!;
    public long RowVersion { get; set; }
    public string? MotivoInhabilitacion { get; set; }
}
