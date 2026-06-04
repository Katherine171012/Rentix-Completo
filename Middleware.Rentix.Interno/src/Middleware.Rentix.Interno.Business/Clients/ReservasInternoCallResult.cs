namespace Middleware.Rentix.Interno.Business.Clients;

public sealed class ReservasInternoCallResult
{
    public int StatusCode { get; init; }
    public object? Body { get; init; }
    public bool UsedGrpc { get; init; }

    public static ReservasInternoCallResult FromProxy(InternoRawResult raw) =>
        new()
        {
            StatusCode = raw.StatusCode,
            Body = raw.Body,
            UsedGrpc = false
        };

    public static ReservasInternoCallResult Ok<T>(int statusCode, T body, bool usedGrpc = true) =>
        new()
        {
            StatusCode = statusCode,
            Body = body,
            UsedGrpc = usedGrpc
        };
}
