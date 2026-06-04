namespace Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Ciudad;

public class CiudadFiltroRequest
{
    public string? NombreCiudad { get; set; }
    public int? IdPais { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
