namespace Middleware.Rentix.Business.Clients.Http;

public interface IClientesInternoRestClient
{
    Task<int> ObtenerOCrearClienteAsync(ClienteUpsertRequest request, CancellationToken cancellationToken = default);
    Task<int> ObtenerOCrearConductorAsync(ConductorUpsertRequest request, CancellationToken cancellationToken = default);
}

public sealed class ClienteUpsertRequest
{
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public string Correo { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
}

public sealed class ConductorUpsertRequest
{
    public string Nombres { get; init; } = string.Empty;
    public string Apellidos { get; init; } = string.Empty;
    public string TipoIdentificacion { get; init; } = string.Empty;
    public string NumeroIdentificacion { get; init; } = string.Empty;
    public string Correo { get; init; } = string.Empty;
    public string Telefono { get; init; } = string.Empty;
    public string FechaVencimientoLicencia { get; init; } = string.Empty;
    public int EdadConductor { get; init; }
}
