using System.Text.Json.Serialization;

namespace Rentix.Localizaciones.Business.DTOs.Booking.Common;

public class BookingApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;
}
