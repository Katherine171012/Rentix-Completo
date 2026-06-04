using System.Net.Security;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Middleware.Rentix.Interno.Api.Grpc;
using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;
using Middleware.Rentix.Interno.Business.Settings;
using Rentix.Grpc.ReservasInterno;

namespace Middleware.Rentix.Interno.Api.GrpcClients;

public sealed class ReservasInternoGrpcClient : IReservasInternoGrpcClient, IDisposable
{
    private readonly RentixInternoGrpcOptions _options;
    private readonly RentixInternoServicesOptions _servicesOptions;
    private readonly ILogger<ReservasInternoGrpcClient> _logger;
    private readonly GrpcChannel? _channel;
    private readonly ReservasInternoService.ReservasInternoServiceClient? _client;
    private readonly Uri? _targetAddress;

    public ReservasInternoGrpcClient(
        IOptions<RentixInternoGrpcOptions> options,
        IOptions<RentixInternoServicesOptions> servicesOptions,
        IHostEnvironment environment,
        ILogger<ReservasInternoGrpcClient> logger)
    {
        _options = options.Value;
        _servicesOptions = servicesOptions.Value;
        _logger = logger;

        if (!_options.Enabled)
        {
            _logger.LogInformation("ReservasInternoGrpcClient: RentixInternoGrpc:Enabled=false; canal gRPC no creado.");
            return;
        }

        if (!RentixInternoGrpcAddressResolver.TryResolve(
                _options.ReservasAddress,
                _servicesOptions.ReservasBaseUrl,
                environment.IsDevelopment(),
                out var address,
                out var note))
        {
            _logger.LogError(
                "ReservasInternoGrpcClient: no se pudo resolver RentixInternoGrpc:ReservasAddress.");
            return;
        }

        if (!string.IsNullOrWhiteSpace(note))
            _logger.LogWarning("{Note}", note);

        if (!Uri.TryCreate(address, UriKind.Absolute, out var uri))
        {
            _logger.LogError("ReservasInternoGrpcClient: URL gRPC inválida: {Address}", address);
            return;
        }

        if (!environment.IsDevelopment() && RentixServiceUrlNormalizer.IsLocalHost(uri.ToString()))
        {
            _logger.LogError("ReservasInternoGrpcClient: en producción no se permite localhost.");
            return;
        }

        _targetAddress = uri;
        _channel = CreateChannel(uri);
        _client = new ReservasInternoService.ReservasInternoServiceClient(_channel);

        _logger.LogInformation(
            "ReservasInternoGrpcClient: canal gRPC en {Target}. Deadline={Deadline}s",
            uri.GetLeftPart(UriPartial.Authority),
            _options.DeadlineSeconds);
    }

    public bool IsReady => _client is not null;

    public Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)> CrearAsync(
        ReservasInternoAuthContext auth,
        CrearReservaRequest request,
        CancellationToken cancellationToken = default) =>
        ExecuteReservaAsync(
            async token =>
            {
                var response = await _client!.CrearReservaAsync(
                    ReservasInternoGrpcMapper.ToCrearRequest(auth, request),
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapReserva(response);
            },
            cancellationToken);

    public Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)> ObtenerPorIdAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default) =>
        ExecuteReservaAsync(
            async token =>
            {
                var response = await _client!.ObtenerReservaPorIdAsync(
                    new ObtenerReservaInternoRequest { Auth = auth, IdReserva = idReserva },
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapReserva(response);
            },
            cancellationToken);

    public Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> ActualizarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        ActualizarReservaRequest request,
        CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            async token =>
            {
                var response = await _client!.ActualizarReservaAsync(
                    ReservasInternoGrpcMapper.ToActualizarRequest(auth, idReserva, request),
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapOperation(response);
            },
            cancellationToken);

    public Task<(int StatusCode, IReadOnlyList<ReservaResponse> Data, string Message, IReadOnlyList<string> Errors)> ListarAsync(
        ReservasInternoAuthContext auth,
        CancellationToken cancellationToken = default) =>
        ExecuteListAsync(
            async token =>
            {
                var response = await _client!.ListarReservasAsync(
                    new ListarReservasInternoRequest { Auth = auth },
                    deadline: Deadline(),
                    cancellationToken: token);

                if (!response.Exito)
                    return (Status(response), Array.Empty<ReservaResponse>(), response.Mensaje, (IReadOnlyList<string>)response.Errors);

                return (Status(response), response.Items.Select(ReservasInternoGrpcMapper.ToReservaDto).ToList(), response.Mensaje, Array.Empty<string>());
            },
            cancellationToken);

    public Task<(int StatusCode, BusinessPagedResult<ReservaResponse>? Data, string Message, IReadOnlyList<string> Errors)> BuscarAsync(
        ReservasInternoAuthContext auth,
        ReservaFiltroRequest request,
        CancellationToken cancellationToken = default) =>
        ExecutePagedAsync(
            async token =>
            {
                var response = await _client!.BuscarReservasAsync(
                    ReservasInternoGrpcMapper.ToBuscarRequest(auth, request),
                    deadline: Deadline(),
                    cancellationToken: token);

                if (!response.Exito || response.Data is null)
                    return (Status(response), null, response.Mensaje, (IReadOnlyList<string>)response.Errors);

                return (Status(response), ReservasInternoGrpcMapper.ToPagedDto(response.Data), response.Mensaje, Array.Empty<string>());
            },
            cancellationToken);

    public Task<(int StatusCode, ConfirmarReservaOutcome? Data, string Message, IReadOnlyList<string> Errors)> ConfirmarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default) =>
        ExecuteConfirmarAsync(
            async token =>
            {
                var response = await _client!.ConfirmarReservaAsync(
                    new ConfirmarReservaInternoRequest { Auth = auth, IdReserva = idReserva },
                    deadline: Deadline(),
                    cancellationToken: token);

                var status = Status(response);
                ConfirmarReservaOutcome? data = response.Data is null
                    ? null
                    : ReservasInternoGrpcMapper.ToConfirmarDto(response.Data);

                return (status, data, response.Mensaje, (IReadOnlyList<string>)response.Errors);
            },
            cancellationToken);

    public Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> CancelarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            async token =>
            {
                var response = await _client!.CancelarReservaAsync(
                    new CancelarReservaInternoRequest { Auth = auth, IdReserva = idReserva },
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapOperation(response);
            },
            cancellationToken);

    public Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> ReprogramarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        ReprogramarReservaRequest request,
        CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            async token =>
            {
                var response = await _client!.ReprogramarReservaAsync(
                    ReservasInternoGrpcMapper.ToReprogramarRequest(auth, idReserva, request),
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapOperation(response);
            },
            cancellationToken);

    public Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> IniciarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            async token =>
            {
                var response = await _client!.IniciarReservaAsync(
                    new ReservaIdInternoRequest { Auth = auth, IdReserva = idReserva },
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapOperation(response);
            },
            cancellationToken);

    public Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> FinalizarAsync(
        ReservasInternoAuthContext auth,
        int idReserva,
        CancellationToken cancellationToken = default) =>
        ExecuteOperationAsync(
            async token =>
            {
                var response = await _client!.FinalizarReservaAsync(
                    new ReservaIdInternoRequest { Auth = auth, IdReserva = idReserva },
                    deadline: Deadline(),
                    cancellationToken: token);
                return MapOperation(response);
            },
            cancellationToken);

    private async Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)> ExecuteReservaAsync(
        Func<CancellationToken, Task<(int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors)>> action,
        CancellationToken cancellationToken)
    {
        EnsureClientReady();
        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);
        try
        {
            return await action(callToken);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex);
        }
    }

    private async Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)> ExecuteOperationAsync(
        Func<CancellationToken, Task<(int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors)>> action,
        CancellationToken cancellationToken)
    {
        EnsureClientReady();
        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);
        try
        {
            return await action(callToken);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex);
        }
    }

    private async Task<(int StatusCode, IReadOnlyList<ReservaResponse> Data, string Message, IReadOnlyList<string> Errors)> ExecuteListAsync(
        Func<CancellationToken, Task<(int StatusCode, IReadOnlyList<ReservaResponse> Data, string Message, IReadOnlyList<string> Errors)>> action,
        CancellationToken cancellationToken)
    {
        EnsureClientReady();
        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);
        try
        {
            return await action(callToken);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex);
        }
    }

    private async Task<(int StatusCode, BusinessPagedResult<ReservaResponse>? Data, string Message, IReadOnlyList<string> Errors)> ExecutePagedAsync(
        Func<CancellationToken, Task<(int StatusCode, BusinessPagedResult<ReservaResponse>? Data, string Message, IReadOnlyList<string> Errors)>> action,
        CancellationToken cancellationToken)
    {
        EnsureClientReady();
        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);
        try
        {
            return await action(callToken);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex);
        }
    }

    private async Task<(int StatusCode, ConfirmarReservaOutcome? Data, string Message, IReadOnlyList<string> Errors)> ExecuteConfirmarAsync(
        Func<CancellationToken, Task<(int StatusCode, ConfirmarReservaOutcome? Data, string Message, IReadOnlyList<string> Errors)>> action,
        CancellationToken cancellationToken)
    {
        EnsureClientReady();
        using var callCts = CreateCallCancellation(cancellationToken, out var callToken);
        try
        {
            return await action(callToken);
        }
        catch (Exception ex)
        {
            throw WrapGrpcException(ex);
        }
    }

    private static (int StatusCode, ReservaResponse? Data, string Message, IReadOnlyList<string> Errors) MapReserva(
        ReservaInternoResponse response)
    {
        var status = Status(response);
        if (!response.Exito)
            return (status, null, response.Mensaje, response.Errors);

        return (status, ReservasInternoGrpcMapper.ToReservaDto(response.Data), response.Mensaje, Array.Empty<string>());
    }

    private static (int StatusCode, OperationResult? Data, string Message, IReadOnlyList<string> Errors) MapOperation(
        OperationResultInternoResponse response)
    {
        var status = Status(response);
        if (response.Data is null)
            return (status, null, response.Mensaje, response.Errors);

        return (status, ReservasInternoGrpcMapper.ToOperationDto(response.Data), response.Mensaje, response.Errors);
    }

    private static int Status(ReservaInternoResponse response) =>
        response.StatusCode > 0 ? response.StatusCode : response.Exito ? 200 : 400;

    private static int Status(OperationResultInternoResponse response) =>
        response.StatusCode > 0 ? response.StatusCode : response.Exito ? 200 : 400;

    private static int Status(ReservaListInternoResponse response) =>
        response.StatusCode > 0 ? response.StatusCode : response.Exito ? 200 : 400;

    private static int Status(ReservaPagedInternoResponse response) =>
        response.StatusCode > 0 ? response.StatusCode : response.Exito ? 200 : 400;

    private static int Status(ConfirmarReservaInternoResponse response) =>
        response.StatusCode > 0 ? response.StatusCode : response.Exito ? 200 : 409;

    private void EnsureClientReady()
    {
        if (_client is not null)
            return;

        throw new InvalidOperationException(
            "Cliente gRPC Interno no inicializado. Revise RentixInternoGrpc:Enabled=true y RentixInternoGrpc:ReservasAddress.");
    }

    private DateTime Deadline() => DateTime.UtcNow.AddSeconds(_options.DeadlineSeconds);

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

        var handler = new SocketsHttpHandler
        {
            EnableMultipleHttp2Connections = true,
            ConnectTimeout = TimeSpan.FromSeconds(Math.Max(1, _options.ConnectTimeoutSeconds)),
            PooledConnectionIdleTimeout = Timeout.InfiniteTimeSpan,
            KeepAlivePingDelay = TimeSpan.FromSeconds(60),
            KeepAlivePingTimeout = TimeSpan.FromSeconds(30)
        };

        if (isHttps)
            handler.SslOptions.ApplicationProtocols = [SslApplicationProtocol.Http2];

        if (_options.AllowUntrustedCertificates)
            handler.SslOptions.RemoteCertificateValidationCallback = static (_, _, _, _) => true;

        return GrpcChannel.ForAddress(
            address,
            new GrpcChannelOptions
            {
                HttpHandler = handler,
                Credentials = isHttps ? ChannelCredentials.SecureSsl : ChannelCredentials.Insecure,
                DisposeHttpClient = true
            });
    }

    private Exception WrapGrpcException(Exception ex)
    {
        var target = _targetAddress?.GetLeftPart(UriPartial.Authority) ?? "(sin destino)";
        return ex switch
        {
            RpcException { StatusCode: StatusCode.DeadlineExceeded } rpc =>
                new TimeoutException($"gRPC Interno superó el deadline hacia {target}.", rpc),
            OperationCanceledException canceled =>
                new TimeoutException($"gRPC Interno cancelado hacia {target}.", canceled),
            _ => new InvalidOperationException($"Error gRPC Interno hacia {target}: {ex.Message}", ex)
        };
    }

    public void Dispose() => _channel?.Dispose();
}
