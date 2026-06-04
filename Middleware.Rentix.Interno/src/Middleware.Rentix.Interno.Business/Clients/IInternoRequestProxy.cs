namespace Middleware.Rentix.Interno.Business.Clients;

/// <summary>Reenvía la petición HTTP entrante al microservicio (mismo path, query, body y headers).</summary>
public interface IInternoRequestProxy
{
    Task<InternoRawResult> ForwardAsync(
        string httpClientName,
        HttpMethod method,
        string relativePath,
        CancellationToken cancellationToken = default);
}
