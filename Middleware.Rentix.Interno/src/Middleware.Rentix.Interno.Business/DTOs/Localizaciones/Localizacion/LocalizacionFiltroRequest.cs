namespace Middleware.Rentix.Interno.Business.DTOs.Localizaciones.Localizacion;

public class LocalizacionFiltroRequest
{
    public string? Parametro { get; set; }
    public string? CodigoLocalizacion { get; set; }
    public string? NombreLocalizacion { get; set; }
    public int? IdCiudad { get; set; }
    public string? EstadoLocalizacion { get; set; }
    public bool SoloActivos { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
