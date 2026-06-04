using System.Text.Json.Serialization;

namespace Rentix.Catalogo.API.Models.Booking;

public class BookingApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;
}
