namespace Rentix.Clientes.Business.DTOs.Conductor;

public class CrearConductorRequest
{
    /// <summary>Opcional; si va vacío se genera un código único (prefijo C) al persistir.</summary>
    public string? CodigoConductor { get; set; }

    public string? CreadoPorUsuario { get; set; }
    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string ConNombre1 { get; set; } = null!;
    public string? ConNombre2 { get; set; }
    public string ConApellido1 { get; set; } = null!;
    public string? ConApellido2 { get; set; }
    public string NumeroLicencia { get; set; } = null!;
    public DateOnly FechaVencimientoLicencia { get; set; }
    public short EdadConductor { get; set; }
    public string ConTelefono { get; set; } = null!;
    public string ConCorreo { get; set; } = null!;
    public string OrigenRegistro { get; set; } = null!;
}
