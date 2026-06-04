using Grpc.Core;
using Rentix.Grpc.ReservasInterno;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;

namespace Rentix.Reservas.API.Grpc;

public sealed class ReservasInternoGrpcService : ReservasInternoService.ReservasInternoServiceBase
{
    private readonly IReservaService _reservas;

    public ReservasInternoGrpcService(IReservaService reservas) => _reservas = reservas;

    public override async Task<ReservaInternoResponse> CrearReserva(
        CrearReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var created = await _reservas.CrearReservaAsync(
                ReservasInternoGrpcMapper.ToCrearDto(request),
                context.CancellationToken);
            return ReservaOk(created, StatusCodes.Status201Created, "Reserva creada exitosamente");
        }
        catch (Exception ex)
        {
            return ReservaError(ex);
        }
    }

    public override async Task<ReservaInternoResponse> ObtenerReservaPorId(
        ObtenerReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var item = await _reservas.ObtenerPorIdAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.Usuario(auth),
                ReservasInternoGrpcMapper.EsAdmin(auth),
                context.CancellationToken);

            if (item is null)
            {
                return new ReservaInternoResponse
                {
                    Exito = false,
                    StatusCode = StatusCodes.Status404NotFound,
                    Mensaje = $"Reserva con ID {request.IdReserva} no encontrada."
                };
            }

            return ReservaOk(item, StatusCodes.Status200OK, "Operación exitosa");
        }
        catch (Exception ex)
        {
            return ReservaError(ex);
        }
    }

    public override async Task<OperationResultInternoResponse> ActualizarReserva(
        ActualizarReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _reservas.ActualizarReservaAsync(
                ReservasInternoGrpcMapper.ToActualizarDto(request),
                context.CancellationToken);
            return OperationOk(result, StatusCodes.Status200OK, result.Message);
        }
        catch (Exception ex)
        {
            return OperationError(ex);
        }
    }

    public override async Task<ReservaListInternoResponse> ListarReservas(
        ListarReservasInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var items = await _reservas.ListarReservasAsync(
                ReservasInternoGrpcMapper.Usuario(auth),
                ReservasInternoGrpcMapper.EsAdmin(auth),
                context.CancellationToken);

            var response = new ReservaListInternoResponse
            {
                Exito = true,
                StatusCode = StatusCodes.Status200OK,
                Mensaje = "Operación exitosa"
            };
            response.Items.AddRange(items.Select(ReservasInternoGrpcMapper.ToPayload));
            return response;
        }
        catch (Exception ex)
        {
            return ListError(ex);
        }
    }

    public override async Task<ReservaPagedInternoResponse> BuscarReservas(
        BuscarReservasInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var filtro = ReservasInternoGrpcMapper.ToFiltroDto(request.Filtro);
            if (!ReservasInternoGrpcMapper.EsAdmin(auth) && string.IsNullOrWhiteSpace(filtro.ResCreadoPorUsuario))
                filtro.ResCreadoPorUsuario = ReservasInternoGrpcMapper.Usuario(auth);

            var page = await _reservas.BuscarReservasAsync(filtro, context.CancellationToken);
            return new ReservaPagedInternoResponse
            {
                Exito = true,
                StatusCode = StatusCodes.Status200OK,
                Mensaje = "Operación exitosa",
                Data = ReservasInternoGrpcMapper.ToPagedPayload(page)
            };
        }
        catch (Exception ex)
        {
            return PagedError(ex);
        }
    }

    public override async Task<ConfirmarReservaInternoResponse> ConfirmarReserva(
        ConfirmarReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var outcome = await _reservas.ConfirmarReservaAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.Usuario(auth),
                ReservasInternoGrpcMapper.EsAdmin(auth),
                ReservasInternoGrpcMapper.EsVendedor(auth),
                context.CancellationToken);

            if (!outcome.Exito)
            {
                return new ConfirmarReservaInternoResponse
                {
                    Exito = false,
                    StatusCode = StatusCodes.Status409Conflict,
                    Mensaje = outcome.Mensaje,
                    Errors = { outcome.Errores },
                    Data = ReservasInternoGrpcMapper.ToConfirmarPayload(outcome)
                };
            }

            return new ConfirmarReservaInternoResponse
            {
                Exito = true,
                StatusCode = StatusCodes.Status200OK,
                Mensaje = outcome.Mensaje,
                Data = ReservasInternoGrpcMapper.ToConfirmarPayload(outcome)
            };
        }
        catch (Exception ex)
        {
            return ConfirmarError(ex);
        }
    }

    public override async Task<OperationResultInternoResponse> CancelarReserva(
        CancelarReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var result = await _reservas.CancelarReservaAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.Usuario(auth),
                ReservasInternoGrpcMapper.EsAdmin(auth),
                ReservasInternoGrpcMapper.EsVendedor(auth),
                context.CancellationToken);

            if (!result.Success)
                return OperationFail(result, StatusCodes.Status409Conflict);

            return OperationOk(result, StatusCodes.Status200OK, result.Message);
        }
        catch (Exception ex)
        {
            return OperationError(ex);
        }
    }

    public override async Task<OperationResultInternoResponse> ReprogramarReserva(
        ReprogramarReservaInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var auth = request.Auth;
            var result = await _reservas.ReprogramarReservaAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.ToReprogramarDto(request),
                ReservasInternoGrpcMapper.Usuario(auth),
                context.CancellationToken);

            if (!result.Success)
                return OperationFail(result, StatusCodes.Status409Conflict);

            return OperationOk(result, StatusCodes.Status200OK, result.Message);
        }
        catch (Exception ex)
        {
            return OperationError(ex);
        }
    }

    public override async Task<OperationResultInternoResponse> IniciarReserva(
        ReservaIdInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _reservas.IniciarReservaAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.Usuario(request.Auth),
                context.CancellationToken);

            if (!result.Success)
                return OperationFail(result, StatusCodes.Status409Conflict);

            return OperationOk(result, StatusCodes.Status200OK, result.Message);
        }
        catch (Exception ex)
        {
            return OperationError(ex);
        }
    }

    public override async Task<OperationResultInternoResponse> FinalizarReserva(
        ReservaIdInternoRequest request,
        ServerCallContext context)
    {
        try
        {
            var result = await _reservas.FinalizarReservaAsync(
                request.IdReserva,
                ReservasInternoGrpcMapper.Usuario(request.Auth),
                context.CancellationToken);

            if (!result.Success)
                return OperationFail(result, StatusCodes.Status409Conflict);

            return OperationOk(result, StatusCodes.Status200OK, result.Message);
        }
        catch (Exception ex)
        {
            return OperationError(ex);
        }
    }

    private static ReservaInternoResponse ReservaOk(
        Rentix.Reservas.Business.DTOs.ReservaResponse data,
        int statusCode,
        string mensaje) =>
        new()
        {
            Exito = true,
            StatusCode = statusCode,
            Mensaje = mensaje,
            Data = ReservasInternoGrpcMapper.ToPayload(data)
        };

    private static ReservaInternoResponse ReservaError(Exception ex)
    {
        var (status, errors) = MapException(ex);
        return new ReservaInternoResponse
        {
            Exito = false,
            StatusCode = status,
            Mensaje = ex.Message,
            Errors = { errors }
        };
    }

    private static OperationResultInternoResponse OperationOk(
        Rentix.Reservas.Business.Common.OperationResult data,
        int statusCode,
        string mensaje) =>
        new()
        {
            Exito = true,
            StatusCode = statusCode,
            Mensaje = mensaje,
            Data = ReservasInternoGrpcMapper.ToOperationPayload(data)
        };

    private static OperationResultInternoResponse OperationFail(
        Rentix.Reservas.Business.Common.OperationResult data,
        int statusCode) =>
        new()
        {
            Exito = false,
            StatusCode = statusCode,
            Mensaje = data.Message,
            Errors = { data.Errors },
            Data = ReservasInternoGrpcMapper.ToOperationPayload(data)
        };

    private static OperationResultInternoResponse OperationError(Exception ex)
    {
        var (status, errors) = MapException(ex);
        return new OperationResultInternoResponse
        {
            Exito = false,
            StatusCode = status,
            Mensaje = ex.Message,
            Errors = { errors }
        };
    }

    private static ReservaListInternoResponse ListError(Exception ex)
    {
        var (status, errors) = MapException(ex);
        return new ReservaListInternoResponse
        {
            Exito = false,
            StatusCode = status,
            Mensaje = ex.Message,
            Errors = { errors }
        };
    }

    private static ReservaPagedInternoResponse PagedError(Exception ex)
    {
        var (status, errors) = MapException(ex);
        return new ReservaPagedInternoResponse
        {
            Exito = false,
            StatusCode = status,
            Mensaje = ex.Message,
            Errors = { errors }
        };
    }

    private static ConfirmarReservaInternoResponse ConfirmarError(Exception ex)
    {
        var (status, errors) = MapException(ex);
        return new ConfirmarReservaInternoResponse
        {
            Exito = false,
            StatusCode = status,
            Mensaje = ex.Message,
            Errors = { errors }
        };
    }

    private static (int StatusCode, IEnumerable<string> Errors) MapException(Exception ex) =>
        ex switch
        {
            ValidationException validation => (StatusCodes.Status400BadRequest, validation.Errors),
            NotFoundException => (StatusCodes.Status404NotFound, Array.Empty<string>()),
            ConflictException => (StatusCodes.Status409Conflict, Array.Empty<string>()),
            BusinessException => (StatusCodes.Status400BadRequest, Array.Empty<string>()),
            _ => (StatusCodes.Status500InternalServerError, Array.Empty<string>())
        };
}
