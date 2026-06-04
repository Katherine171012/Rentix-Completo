namespace Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Ciudad;

public class CrearCiudadRequest
{
    public string NombreCiudad { get; set; } = null!;
    public int IdPais { get; set; }
}
