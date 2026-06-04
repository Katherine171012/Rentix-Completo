namespace Rentix.Reservas.Business.DTOs.Booking;

/// <summary>Entrada para confirmar reserva con facturación (gRPC interno). IDs de cliente/conductores ya resueltos en middleware.</summary>
public sealed class BookingConfirmarReservaDto
{
    public string? CodigoReserva { get; init; }
    public int IdCliente { get; init; }
    public int IdVehiculo { get; init; }
    public int IdLocalizacionRecogida { get; init; }
    public int IdLocalizacionDevolucion { get; init; }
    public string FechaRecogida { get; init; } = string.Empty;
    public string HoraRecogida { get; init; } = string.Empty;
    public string FechaDevolucion { get; init; } = string.Empty;
    public string HoraDevolucion { get; init; } = string.Empty;
    public string? Observaciones { get; init; }
    public string OrigenCanalReserva { get; init; } = "BOOKING";
    public string CreadoPorUsuario { get; init; } = "BOOKING_V2";
    public string ServicioOrigen { get; init; } = "BOOKING_V2";
    public IReadOnlyList<BookingConfirmarConductorDto> Conductores { get; init; } = Array.Empty<BookingConfirmarConductorDto>();
    public IReadOnlyList<BookingConfirmarExtraDto> Extras { get; init; } = Array.Empty<BookingConfirmarExtraDto>();
    public string CodigoInternoVehiculo { get; init; } = string.Empty;
    public string NombreMarca { get; init; } = string.Empty;
    public string NombreModelo { get; init; } = string.Empty;
}

public sealed class BookingConfirmarConductorDto
{
    public int IdConductor { get; init; }
    public string TipoConductor { get; init; } = string.Empty;
    public bool EsPrincipal { get; init; }
    public string EstadoReservaConductor { get; init; } = "ACT";
}

public sealed class BookingConfirmarExtraDto
{
    public int IdExtra { get; init; }
    public int Cantidad { get; init; }
}

public sealed class BookingConfirmarReservaResultDto
{
    public string CodigoReserva { get; init; } = string.Empty;
    public string EstadoReserva { get; init; } = string.Empty;
    public string FechaReservaUtc { get; init; } = string.Empty;
    public int CantidadDias { get; init; }
    public string NumeroFactura { get; init; } = string.Empty;
    public string EstadoFactura { get; init; } = string.Empty;
    public string FechaEmisionFactura { get; init; } = string.Empty;
    public decimal SubtotalVehiculo { get; init; }
    public decimal SubtotalExtras { get; init; }
    public decimal Subtotal { get; init; }
    public decimal Iva { get; init; }
    public decimal Total { get; init; }
    public string CodigoInternoVehiculo { get; init; } = string.Empty;
    public string NombreMarca { get; init; } = string.Empty;
    public string NombreModelo { get; init; } = string.Empty;
    public string FechaInicio { get; init; } = string.Empty;
    public string FechaFin { get; init; } = string.Empty;
    public string HoraInicio { get; init; } = string.Empty;
    public string HoraFin { get; init; } = string.Empty;
}
