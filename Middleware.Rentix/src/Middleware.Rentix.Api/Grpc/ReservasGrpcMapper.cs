using Middleware.Rentix.Api.Grpc.Models;
using Middleware.Rentix.Business.Booking.Dtos;
using Rentix.Grpc.Reservas;

namespace Middleware.Rentix.Api.Grpc;

internal static class ReservasGrpcMapper
{
    public static ConfirmarReservaRequest ToProto(ConfirmarReservaGrpcRequest request) =>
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
            Observaciones = request.Observaciones ?? string.Empty,
            OrigenCanalReserva = request.OrigenCanalReserva,
            SubtotalVehiculo = request.SubtotalVehiculo,
            SubtotalExtras = request.SubtotalExtras,
            SubtotalReserva = request.SubtotalReserva,
            ValorIva = request.ValorIva,
            TotalReserva = request.TotalReserva,
            CreadoPorUsuario = request.CreadoPorUsuario,
            ServicioOrigen = request.ServicioOrigen,
            CodigoInternoVehiculo = request.CodigoInternoVehiculo,
            NombreMarca = request.NombreMarca,
            NombreModelo = request.NombreModelo,
            Conductores =
            {
                request.Conductores.Select(c => new ConductorGrpc
                {
                    IdConductor = c.IdConductor,
                    TipoConductor = c.TipoConductor,
                    EsPrincipal = c.EsPrincipal,
                    EstadoReservaConductor = c.EstadoReservaConductor
                })
            },
            Extras =
            {
                request.Extras.Select(e => new ExtraGrpc
                {
                    IdExtra = e.IdExtra,
                    Cantidad = e.Cantidad,
                    ValorUnitario = e.ValorUnitario,
                    Subtotal = e.Subtotal
                })
            }
        };

    public static ConfirmarReservaGrpcRequest FromBooking(
        BookingCrearReservaRequestDto request,
        BookingCrearReservaContext context) =>
        new()
        {
            IdCliente = context.IdCliente,
            IdVehiculo = request.IdVehiculo,
            IdLocalizacionRecogida = request.IdLocalizacionRecogida,
            IdLocalizacionDevolucion = request.IdLocalizacionDevolucion,
            FechaRecogida = request.FechaInicio,
            HoraRecogida = request.HoraInicio,
            FechaDevolucion = request.FechaFin,
            HoraDevolucion = request.HoraFin,
            Observaciones = request.Observaciones,
            OrigenCanalReserva = "BOOKING",
            CreadoPorUsuario = "BOOKING_V2",
            ServicioOrigen = "BOOKING_V2",
            CodigoInternoVehiculo = context.Vehiculo.CodigoInterno,
            NombreMarca = context.Vehiculo.Marca,
            NombreModelo = context.Vehiculo.Modelo,
            Conductores = context.Conductores.Select(c => new ConductorGrpcModel
            {
                IdConductor = c.IdConductor,
                EsPrincipal = c.EsPrincipal,
                TipoConductor = c.EsPrincipal ? "PRI" : "ADI",
                EstadoReservaConductor = "ACT"
            }).ToList(),
            Extras = (request.Extras ?? new List<BookingExtraLineaRequestDto>())
                .Select(e => new ExtraGrpcModel { IdExtra = e.IdExtra, Cantidad = e.Cantidad })
                .ToList()
        };
}
