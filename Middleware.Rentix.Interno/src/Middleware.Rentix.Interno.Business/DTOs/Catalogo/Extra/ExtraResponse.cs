namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.Extra;

public class ExtraResponse
{
    public int IdExtra { get; set; }
    public string CodigoExtra { get; set; } = null!;
    public string NombreExtra { get; set; } = null!;
    public string DescripcionExtra { get; set; } = null!;
    public decimal ValorFijo { get; set; }
    public string EstadoExtra { get; set; } = null!;
    public bool EsEliminado { get; set; }
}
