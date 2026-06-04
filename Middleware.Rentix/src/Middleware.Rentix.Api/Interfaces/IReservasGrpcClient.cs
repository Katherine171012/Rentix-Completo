using Middleware.Rentix.Api.Grpc.Models;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;

namespace Middleware.Rentix.Api.Interfaces;

/// <summary>
/// Cliente gRPC hacia MS.Reservas (stubs desde Protos/reservas.proto).
/// </summary>
public interface IReservasGrpcClient
{
    Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default);

    Task<DownstreamResult<BookingCrearReservaDataDto>> ConfirmarReservaConFacturacionAsync(
        ConfirmarReservaGrpcRequest request,
        CancellationToken cancellationToken = default);
}
