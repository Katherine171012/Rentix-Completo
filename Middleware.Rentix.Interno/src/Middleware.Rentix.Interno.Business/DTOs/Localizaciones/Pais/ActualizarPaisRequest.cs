namespace Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Pais;

public class ActualizarPaisRequest
{
    public int IdPais { get; set; }
    public string NombrePais { get; set; } = null!;
}
