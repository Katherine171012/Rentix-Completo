using System.Net.Security;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Api.Grpc;
using Middleware.Rentix.Api.Grpc.Models;
using Middleware.Rentix.Api.Interfaces;
using Middleware.Rentix.Business.Booking.Common;
using Middleware.Rentix.Business.Booking.Dtos;
using Middleware.Rentix.Business.Settings;
using Rentix.Grpc.Reservas;

namespace Middleware.Rentix.Api.GrpcClients;

public sealed class ReservasGrpcClient : IReservasGrpcClient, IDisposable
{
    private readonly RentixGrpcOptions _options;
    private readonly ILogger<ReservasGrpcClient> _logger;
    private readonly GrpcChannel? _channel;
    private readonly ReservasService.ReservasServiceClient? _client;
    private readonly Uri? _targetAddress;

    public ReservasGrpcClient(
        IOptions<RentixGrpcOptions> options,
        IOptions<RentixServicesOptions> rentixServices,
        IHostEnvironment environment,
        ILogger<ReservasGrpcClient> logger)
    {
        _options = options.Value;
        _logger = logger;

        if (!_options.Enabled)
        {
            _logger.LogInformation("ReservasGrpcClient: RentixGrpc:Enabled=false; canal gRPC no creado.");
            return;
        }

        if (!RentixGrpcAddressResolver.TryResolve(
                _options.ReservasAddress,
                rentixServices.Value.ReservasBaseUrl,
                environment.IsDevelopment(),
                out var address,
                out var note))
        {
            _logger.LogError(
                "ReservasGrpcClient: no se pudo resolver RentixGrpc:ReservasAddress. Configure HTTPS de Reservas o RentixServices:ReservasBaseUrl.");
            return;
        }

        if (!string.IsNullOrWhiteSpace(note))
            _logger.LogWarning("{Note}", note);

        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri))
        {
            _logger.LogError("ReservasGrpcClient: URL gRPC inválida tras resolver: {Address}", address);
            return;
        }

        if (!environment.IsDevelopment() && RentixServiceUrlNormalizer.IsLocalHost(uri.ToString()))
        {
            _logger.LogError(
                "ReservasGrpcClient: en producción no se permite localhost. ReservasAddress={Address}",
                uri);
            return;
        }

        _targetAddress = uri;
        _channel = CreateChannel(uri);
        _client = new ReservasService.ReservasServiceClient(_channel);

        var transport = uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            ? "HTTP/2 + TLS (Azure App Service)"
            : "HTTP/2 h2c (local)";

        _logger.LogInformation(
            "ReservasGrpcClient: canal gRPC en {Target} ({Transport}). Deadline={Deadline}s, ConnectTimeout={Connect}s",
            uri.GetLeftPart(UriPartial.Authority),
            transport,
            _options.DeadlineSeconds,
            _options.ConnectTimeoutSeconds);
    }

    public async Task<DownstreamResult<BookingDisponibilidadDataDto>> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default)
    {
        EnsureClientReady();

        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);

        try
        {
            var deadline = DateTime.UtcNow.AddSeconds(_options.DeadlineSeconds);
            var response = await _client!.VerificarDisponibilidadAsync(
                new VerificarDisponibilidadRequest
                {
                    IdVehiculo = idVehiculo,
                    IdLocalizacion = idLocalizacion,
                    FechaRecogida = fechaRecogida,
                    FechaDevolucion = fechaDevolucion
                },
                deadline: deadline,
                cancellationToken: callToken);

            return MapDisponibilidadResponse(response);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex, "VerificarDisponibilidad");
        }
    }

    public async Task<DownstreamResult<BookingCrearReservaDataDto>> ConfirmarReservaConFacturacionAsync(
        ConfirmarReservaGrpcRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureClientReady();

        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);

        try
        {
            var deadline = DateTime.UtcNow.AddSeconds(_options.DeadlineSeconds);
            var response = await _client!.ConfirmarReservaConFacturacionAsync(
                ReservasGrpcMapper.ToProto(request),
                deadline: deadline,
                cancellationToken: callToken);

            return MapConfirmarResponse(response, request);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex, "ConfirmarReservaConFacturacion");
        }
    }

    private void EnsureClientReady()
    {
        if (_client is not null)
            return;

        throw new InvalidOperationException(
            "Cliente gRPC no inicializado. Revise RentixGrpc:Enabled=true, RentixGrpc:ReservasAddress (HTTPS Azure, sin localhost) " +
            "y WEBSITE_HTTP20_ENABLED=1 en el App Service de Reservas.");
    }

    private CancellationTokenSource CreateCallCancellation(
        CancellationToken callerToken,
        out CancellationToken callToken)
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(callerToken);
        cts.CancelAfter(TimeSpan.FromSeconds(Math.Max(1, _options.DeadlineSeconds)));
        callToken = cts.Token;
        return cts;
    }

    private GrpcChannel CreateChannel(Uri address)
    {
        var isHttps = address.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

        if (!isHttps)
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

        var connectTimeout = TimeSpan.FromSeconds(Math.Max(1, _options.ConnectTimeoutSeconds));

        var handler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true,
            ConnectTimeout = connectTimeout,
            PooledConnectionIdleTimeout = Timeout.InfiniteTimeSpan,
            KeepAlivePingDelay = TimeSpan.FromSeconds(60),
            KeepAlivePingTimeout = TimeSpan.FromSeconds(30),
        };

        if (isHttps)
        {
            handler.SslOptions.ApplicationProtocols = [SslApplicationProtocol.Http2];
        }

        if (_options.AllowUntrustedCertificates)
        {
            handler.SslOptions.RemoteCertificateValidationCallback =
                static (_, _, _, _) => true;
        }

        return GrpcChannel.ForAddress(
            address,
            new GrpcChannelOptions
            {
                HttpHandler = handler,
                Credentials = isHttps ? ChannelCredentials.SecureSsl : ChannelCredentials.Insecure,
                DisposeHttpClient = true
            });
    }

    private static DownstreamResult<BookingDisponibilidadDataDto> MapDisponibilidadResponse(
        VerificarDisponibilidadResponse response)
    {
        if (response.Exito && response.Data is not null)
        {
            return DownstreamResult<BookingDisponibilidadDataDto>.Ok(
                response.StatusCode > 0 ? response.StatusCode : 200,
                string.IsNullOrWhiteSpace(response.Mensaje) ? "Operación exitosa" : response.Mensaje,
                new BookingDisponibilidadDataDto
                {
                    IdVehiculo = response.Data.IdVehiculo,
                    IdLocalizacion = response.Data.IdLocalizacion,
                    Disponibilidad = new BookingDisponibilidadRangoDto
                    {
                        Disponible = response.Data.Disponible,
                        FechaRecogida = response.Data.FechaRecogida,
                        FechaDevolucion = response.Data.FechaDevolucion
                    }
                });
        }

        var status = response.StatusCode > 0 ? response.StatusCode : 400;
        return DownstreamResult<BookingDisponibilidadDataDto>.Fail(
            status,
            string.IsNullOrWhiteSpace(response.Mensaje) ? "Error al verificar disponibilidad." : response.Mensaje);
    }

    private static DownstreamResult<BookingCrearReservaDataDto> MapConfirmarResponse(
        ConfirmarReservaResponse response,
        ConfirmarReservaGrpcRequest request)
    {
        if (response.Exito)
        {
            var codigo = response.CodigoReserva;
            const string basePath = "/api/v2/booking/reservas";
            return DownstreamResult<BookingCrearReservaDataDto>.Ok(
                201,
                string.IsNullOrWhiteSpace(response.Mensaje) ? "Reserva creada exitosamente" : response.Mensaje,
                new BookingCrearReservaDataDto
                {
                    CodigoReserva = codigo,
                    EstadoReserva = response.EstadoReserva,
                    FechaReservaUtc = response.FechaReservaUtc,
                    Vehiculo = new BookingVehiculoResumenDto
                    {
                        IdVehiculo = request.IdVehiculo,
                        CodigoInterno = request.CodigoInternoVehiculo,
                        Marca = request.NombreMarca,
                        Modelo = request.NombreModelo
                    },
                    FechaInicio = request.FechaRecogida,
                    FechaFin = request.FechaDevolucion,
                    HoraInicio = request.HoraRecogida,
                    HoraFin = request.HoraDevolucion,
                    CantidadDias = response.CantidadDias,
                    SubtotalVehiculo = (decimal)response.SubtotalVehiculo,
                    SubtotalExtras = (decimal)response.SubtotalExtras,
                    Subtotal = (decimal)response.Subtotal,
                    Iva = (decimal)response.Iva,
                    Total = (decimal)response.Total,
                    Links = new BookingReservaLinksDto
                    {
                        Self = new BookingHrefDto { Href = $"{basePath}/{codigo}" },
                        Cancelar = new BookingHrefDto { Href = $"{basePath}/{codigo}/cancelar" }
                    }
                });
        }

        var status = MapConfirmarErrorStatus(response.CodigoError);
        return DownstreamResult<BookingCrearReservaDataDto>.Fail(
            status,
            string.IsNullOrWhiteSpace(response.Mensaje) ? "Error al confirmar reserva." : response.Mensaje);
    }

    private Exception WrapGrpcException(Exception ex, string operation)
    {
        var target = _targetAddress?.GetLeftPart(UriPartial.Authority) ?? "(sin destino)";

        return ex switch
        {
            RpcException { StatusCode: StatusCode.DeadlineExceeded } rpc =>
                new TimeoutException(
                    $"gRPC {operation} superó el deadline de {_options.DeadlineSeconds}s hacia {target}.",
                    rpc),
            OperationCanceledException canceled => new TimeoutException(
                $"gRPC {operation} cancelado tras {_options.DeadlineSeconds}s (conexión o RPC) hacia {target}.",
                canceled),
            _ => new InvalidOperationException(
                $"Error gRPC en {operation} hacia {target}: {ex.Message}. " +
                "Verifique WEBSITE_HTTP20_ENABLED=1 en Reservas y RentixGrpc:ReservasAddress HTTPS.",
                ex)
        };
    }

    private static int MapConfirmarErrorStatus(string? codigoError) =>
        codigoError switch
        {
            "CONFLICT" => 409,
            "VALIDATION_BUSINESS" or "INVALID_DATES" => 422,
            _ => 400
        };

    public void Dispose() => _channel?.Dispose();
}
