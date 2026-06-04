namespace Middleware.Rentix.Interno.Business.DTOs.Catalogo.Extra;

public class ActualizarExtraRequest
{
    public int IdExtra { get; set; }
    public string NombreExtra { get; set; } = null!;
    public string DescripcionExtra { get; set; } = null!;
    public decimal ValorFijo { get; set; }
    public string? ModificadoPorUsuario { get; set; }
}
