using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Api.Grpc;
using Middleware.Rentix.Api.Interfaces;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Clients.Http;
using Middleware.Rentix.Business.Settings;

namespace Middleware.Rentix.Api.Clients;

/// <summary>
/// Cliente compuesto hacia MS.Reservas: gRPC obligatorio cuando RentixGrpc:Enabled=true.
/// Consultar reserva siempre usa REST. Fallback REST solo si RentixGrpc:FallbackToRest=true.
/// </summary>
public sealed class ReservasBookingClient : IReservasBookingRestClient
{
    private readonly ReservasBookingRestClient _rest;
    private readonly IReservasGrpcClient _grpc;
    private readonly IOptions<RentixGrpcOptions> _grpcOptions;
    private readonly ILogger<ReservasBookingClient> _logger;

    public ReservasBookingClient(
        ReservasBookingRestClient rest,
        IReservasGrpcClient grpc,
        IOptions<RentixGrpcOptions> grpcOptions,
        ILogger<ReservasBookingClient> logger)
    {
        _rest = rest;
        _grpc = grpc;
        _grpcOptions = grpcOptions;
        _logger = logger;
    }

    public async Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default)
    {
        var options = _grpcOptions.Value;

        if (!options.Enabled)
        {
            _logger.LogInformation(
                "VerificarDisponibilidad vía REST (RentixGrpc:Enabled=false).");
            return await _rest.VerificarDisponibilidadAsync(
                idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken);
        }

        _logger.LogInformation(
            "Usando gRPC para VerificarDisponibilidad (deadline {Deadline}s, sin timeout REST de 300s).",
            options.DeadlineSeconds);

        try
        {
            return await _grpc.VerificarDisponibilidadAsync(
                idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, CancellationToken.None);
        }
        catch (Exception ex) when (options.FallbackToRest)
        {
            _logger.LogWarning(ex, "Usando REST fallback para VerificarDisponibilidad");

            return await _rest.VerificarDisponibilidadAsync(
                idVehiculo, idLocalizacion, fechaRecogida, fechaDevolucion, cancellationToken);
        }
    }

    public async Task<DownstreamResult<BookingCrearReservaDataDto>> CrearReservaAsync(
        BookingCrearReservaRequestDto request,
        BookingCrearReservaContext? grpcContext = null,
        CancellationToken cancellationToken = default)
    {
        var options = _grpcOptions.Value;

        if (!options.Enabled || grpcContext is null)
        {
            return await _rest.CrearReservaAsync(request, grpcContext: null, cancellationToken);
        }

        _logger.LogInformation(
            "Usando gRPC para ConfirmarReservaConFacturacion (deadline {Deadline}s).",
            options.DeadlineSeconds);

        try
        {
            var grpcRequest = ReservasGrpcMapper.FromBooking(request, grpcContext);
            return await _grpc.ConfirmarReservaConFacturacionAsync(grpcRequest, CancellationToken.None);
        }
        catch (Exception ex) when (options.FallbackToRest)
        {
            _logger.LogWarning(ex, "Usando REST fallback para ConfirmarReservaConFacturacion");
            return await _rest.CrearReservaAsync(request, grpcContext: null, cancellationToken);
        }
    }

    public Task<DownstreamResult<BookingConsultaReservaDataDto>> ConsultarReservaAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default) =>
        _rest.ConsultarReservaAsync(codigoReserva, cancellationToken);
}
