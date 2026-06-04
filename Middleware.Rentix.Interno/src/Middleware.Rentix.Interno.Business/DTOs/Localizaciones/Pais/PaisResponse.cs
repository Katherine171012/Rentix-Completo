namespace Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Pais;

public class PaisResponse
{
    public int IdPais { get; set; }
    public string NombrePais { get; set; } = null!;
    public string EstadoPais { get; set; } = null!;
    public bool EsEliminado { get; set; }
}
