using System.Text.Json.Serialization;

namespace Rentix.Catalogo.API.Models.Booking;

public class BookingApiEnvelope<T>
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
