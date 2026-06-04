namespace Rentix.Clientes.DataAccess.Repositories;

/// <summary>Criterios de búsqueda paginada de clientes (capa acceso a datos).</summary>
public sealed class ClienteListFilter
{
    public string? Parametro { get; init; }
    public string? Nombres { get; init; }
    public string? Apellidos { get; init; }
    public string? NumeroIdentificacion { get; init; }
    public string? Correo { get; init; }
    public string? Estado { get; init; }
    public bool SoloActivos { get; init; }
    public bool InactivosAlFinal { get; init; } = true;
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
