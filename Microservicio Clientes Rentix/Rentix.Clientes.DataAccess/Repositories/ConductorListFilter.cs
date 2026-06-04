namespace Rentix.Clientes.DataAccess.Repositories;

public sealed class ConductorListFilter
{
    public string? Parametro { get; init; }
    public string? Nombre { get; init; }
    public string? TipoIdentificacion { get; init; }
    public string? NumeroIdentificacion { get; init; }
    public string? NumeroLicencia { get; init; }
    public string? EstadoConductor { get; init; }
    public bool SoloActivos { get; init; }
    public bool InactivosAlFinal { get; init; } = true;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
