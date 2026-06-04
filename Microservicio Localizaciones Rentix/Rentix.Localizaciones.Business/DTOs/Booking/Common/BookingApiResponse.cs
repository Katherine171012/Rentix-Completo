using System.Text.Json.Serialization;

namespace Rentix.Localizaciones.Business.DTOs.Booking.Common;

public class BookingApiResponse<T>
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    public static BookingApiResponse<T> Ok(T data, string mensaje = "Operación exitosa") =>
        new()
        {
            Status = 200,
            Mensaje = mensaje,
            Data = data
        };
}
