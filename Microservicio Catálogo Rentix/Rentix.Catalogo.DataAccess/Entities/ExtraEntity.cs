namespace Rentix.Catalogo.DataAccess.Entities;

public class ExtraEntity
{
    public int IdExtra { get; set; }
    public Guid ExtraGuid { get; set; }
    public string CodigoExtra { get; set; } = null!;
    public string NombreExtra { get; set; } = null!;
    public string DescripcionExtra { get; set; } = null!;
    public decimal ValorFijo { get; set; }
    public string EstadoExtra { get; set; } = null!;
    public bool EsEliminado { get; set; }
    public DateTime FechaRegistroUtc { get; set; }
    public string CreadoPorUsuario { get; set; } = null!;
    public string? ModificadoPorUsuario { get; set; }
    public DateTime? FechaModificacionUtc { get; set; }
    public string? ModificadoDesdeIp { get; set; }
    public DateTime? FechaInhabilitacionUtc { get; set; }
    public long RowVersion { get; set; }
    public string OrigenRegistro { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }
}
