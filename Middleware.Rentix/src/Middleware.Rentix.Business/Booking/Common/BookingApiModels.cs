using System.Text.Json.Serialization;

namespace Middleware.Rentix.Business.Booking.Common;

public sealed class BookingApiEnvelope<T>
{
    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; init; } = string.Empty;

    [JsonPropertyName("data")]
    public T? Data { get; init; }

    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Errors { get; init; }
}

public sealed class BookingApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; init; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; init; } = string.Empty;

    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Errors { get; init; }
}

public sealed class DownstreamResult<T>
{
    public int StatusCode { get; init; }
    public string Mensaje { get; init; } = string.Empty;
    public T? Data { get; init; }
    public IReadOnlyList<string>? Errors { get; init; }
    public bool IsSuccess => StatusCode is >= 200 and < 300;

    public static DownstreamResult<T> Ok(int statusCode, string mensaje, T data) =>
        new() { StatusCode = statusCode, Mensaje = mensaje, Data = data };

    public static DownstreamResult<T> Fail(int statusCode, string mensaje, IReadOnlyList<string>? errors = null) =>
        new() { StatusCode = statusCode, Mensaje = mensaje, Errors = errors };
}
