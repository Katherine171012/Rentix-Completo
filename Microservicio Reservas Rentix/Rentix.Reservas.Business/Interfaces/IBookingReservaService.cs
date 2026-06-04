using Rentix.Reservas.Business.DTOs.Booking;

namespace Rentix.Reservas.Business.Interfaces;

public interface IBookingReservaService
{
    /// <summary>E3 — disponibilidad real (reservas). Requerido antes de crear reserva (E8).</summary>
    Task<BookingDisponibilidadDataDto> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default);

    Task<BookingCrearReservaDataDto> CrearReservaBookingAsync(
        BookingCrearReservaRequestDto request,
        CancellationToken cancellationToken = default);

    /// <summary>Confirmación transaccional reserva + conductores + extras + factura (gRPC interno).</summary>
    Task<BookingConfirmarReservaResultDto> ConfirmarReservaConFacturacionAsync(
        BookingConfirmarReservaDto request,
        CancellationToken cancellationToken = default);

    Task<BookingConsultaReservaDataDto?> ObtenerPorCodigoAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default);
}
