namespace Middleware.Rentix.Interno.Business.DTOs.Seguridad.Auditoria;

public class AuditoriaFiltroRequest
{
    public string? TablaAfectada { get; set; }
    public string? Operacion { get; set; }
    public string? UsuarioEjecutor { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
