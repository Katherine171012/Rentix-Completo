namespace Middleware.Rentix.Interno.Business.Clients;

/// <summary>Respuesta HTTP cruda del microservicio (mismo JSON que devuelve el MS).</summary>
public sealed class InternoRawResult
{
    public int StatusCode { get; init; }
    public string? ContentType { get; init; }
    public string? Body { get; init; }
    public bool IsSuccess => StatusCode is >= 200 and < 300;
}
