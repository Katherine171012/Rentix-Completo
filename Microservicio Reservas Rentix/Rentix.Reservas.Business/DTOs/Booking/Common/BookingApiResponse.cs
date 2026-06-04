using System.Text.Json.Serialization;

namespace Rentix.Reservas.Business.DTOs.Booking.Common;

public class BookingApiResponse<T>
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    public static BookingApiResponse<T> Ok(T data, int status = 200, string mensaje = "Operación exitosa") =>
        new() { Status = status, Mensaje = mensaje, Data = data };
}

public class BookingApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("mensaje")]
    public string Mensaje { get; set; } = string.Empty;
}
