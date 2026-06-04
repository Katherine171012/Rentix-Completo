using Grpc.Core;
using Rentix.Grpc.Reservas;
using Rentix.Reservas.Business.DTOs.Booking;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;

namespace Rentix.Reservas.API.Grpc;

public sealed class ReservasGrpcService : ReservasService.ReservasServiceBase
{
    private readonly IBookingReservaService _booking;

    public ReservasGrpcService(IBookingReservaService booking) => _booking = booking;

    public override async Task<VerificarDisponibilidadResponse> VerificarDisponibilidad(
        VerificarDisponibilidadRequest request,
        ServerCallContext context)
    {
        try
        {
            var data = await _booking.VerificarDisponibilidadAsync(
                request.IdVehiculo,
                request.IdLocalizacion,
                request.FechaRecogida,
                request.FechaDevolucion,
                context.CancellationToken);

            return new VerificarDisponibilidadResponse
            {
                Exito = true,
                StatusCode = StatusCodes.Status200OK,
                Mensaje = "Operación exitosa",
                Data = new BookingDisponibilidadPayload
                {
                    IdVehiculo = data.IdVehiculo,
                    IdLocalizacion = data.IdLocalizacion,
                    Disponible = data.Disponibilidad.Disponible,
                    FechaRecogida = data.Disponibilidad.FechaRecogida,
                    FechaDevolucion = data.Disponibilidad.FechaDevolucion
                }
            };
        }
        catch (BookingValidationException ex)
        {
            return new VerificarDisponibilidadResponse
            {
                Exito = false,
                StatusCode = ex.EsFechasInvalidas
                    ? StatusCodes.Status422UnprocessableEntity
                    : StatusCodes.Status400BadRequest,
                Mensaje = ex.Message,
                EsFechasInvalidas = ex.EsFechasInvalidas
            };
        }
        catch (DatabaseTimeoutException ex)
        {
            return new VerificarDisponibilidadResponse
            {
                Exito = false,
                StatusCode = StatusCodes.Status503ServiceUnavailable,
                Mensaje = ex.Message
            };
        }
        catch (Exception ex)
        {
            return new VerificarDisponibilidadResponse
            {
                Exito = false,
                StatusCode = StatusCodes.Status500InternalServerError,
                Mensaje = ex.Message
            };
        }
    }

    public override async Task<ConfirmarReservaResponse> ConfirmarReservaConFacturacion(
        ConfirmarReservaRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _booking.ConfirmarReservaConFacturacionAsync(
                MapConfirmarRequest(request),
                context.CancellationToken);

            return new ConfirmarReservaResponse
            {
                Exito = true,
                Mensaje = "Reserva confirmada con facturación",
                CodigoReserva = result.CodigoReserva,
                EstadoReserva = result.EstadoReserva,
                FechaReservaUtc = result.FechaReservaUtc,
                CantidadDias = result.CantidadDias,
                NumeroFactura = result.NumeroFactura,
                EstadoFactura = result.EstadoFactura,
                FechaEmisionFactura = result.FechaEmisionFactura,
                SubtotalVehiculo = (double)result.SubtotalVehiculo,
                SubtotalExtras = (double)result.SubtotalExtras,
                Subtotal = (double)result.Subtotal,
                Iva = (double)result.Iva,
                Total = (double)result.Total
            };
        }
        catch (ConflictException ex)
        {
            return ErrorConfirmar(ex.Message, "CONFLICT");
        }
        catch (ValidationException ex) when (ex.Message.Contains("validación de negocio", StringComparison.OrdinalIgnoreCase))
        {
            return ErrorConfirmar(ex.Message, "VALIDATION_BUSINESS");
        }
        catch (ValidationException ex)
        {
            return ErrorConfirmar(ex.Message, "VALIDATION");
        }
        catch (BookingValidationException ex)
        {
            return ErrorConfirmar(ex.Message, ex.EsFechasInvalidas ? "INVALID_DATES" : "VALIDATION");
        }
        catch (DatabaseTimeoutException ex)
        {
            return ErrorConfirmar(ex.Message, "DATABASE_TIMEOUT");
        }
        catch (Exception ex)
        {
            return ErrorConfirmar(ex.Message, "INTERNAL_ERROR");
        }
    }

    private static BookingConfirmarReservaDto MapConfirmarRequest(ConfirmarReservaRequest request) =>
        new()
        {
            CodigoReserva = request.CodigoReserva,
            IdCliente = request.IdCliente,
            IdVehiculo = request.IdVehiculo,
            IdLocalizacionRecogida = request.IdLocalizacionRecogida,
            IdLocalizacionDevolucion = request.IdLocalizacionDevolucion,
            FechaRecogida = request.FechaRecogida,
            HoraRecogida = request.HoraRecogida,
            FechaDevolucion = request.FechaDevolucion,
            HoraDevolucion = request.HoraDevolucion,
            Observaciones = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones,
            OrigenCanalReserva = string.IsNullOrWhiteSpace(request.OrigenCanalReserva) ? "BOOKING" : request.OrigenCanalReserva,
            CreadoPorUsuario = string.IsNullOrWhiteSpace(request.CreadoPorUsuario) ? "BOOKING_V2" : request.CreadoPorUsuario,
            ServicioOrigen = string.IsNullOrWhiteSpace(request.ServicioOrigen) ? "BOOKING_V2" : request.ServicioOrigen,
            Conductores = request.Conductores.Select(c => new BookingConfirmarConductorDto
            {
                IdConductor = c.IdConductor,
                TipoConductor = c.TipoConductor,
                EsPrincipal = c.EsPrincipal,
                EstadoReservaConductor = string.IsNullOrWhiteSpace(c.EstadoReservaConductor) ? "ACT" : c.EstadoReservaConductor
            }).ToList(),
            Extras = request.Extras.Select(e => new BookingConfirmarExtraDto
            {
                IdExtra = e.IdExtra,
                Cantidad = e.Cantidad
            }).ToList(),
            CodigoInternoVehiculo = request.CodigoInternoVehiculo,
            NombreMarca = request.NombreMarca,
            NombreModelo = request.NombreModelo
        };

    private static ConfirmarReservaResponse ErrorConfirmar(string mensaje, string codigoError) =>
        new()
        {
            Exito = false,
            Mensaje = mensaje,
            CodigoError = codigoError
        };
}
