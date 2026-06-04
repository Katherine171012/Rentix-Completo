using Rentix.Grpc.ReservasInterno;
using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;

namespace Rentix.Reservas.API.Grpc;

internal static class ReservasInternoGrpcMapper
{
    private const string DateTimeFormat = "O";
    private const string DateOnlyFormat = "yyyy-MM-dd";

    public static CrearReservaRequest ToCrearDto(CrearReservaInternoRequest request)
    {
        var auth = request.Auth;
        return new CrearReservaRequest
        {
            ResIdCliente = request.ResIdCliente,
            ResIdVehiculo = request.ResIdVehiculo,
            ResFechaInicio = ParseDateTime(request.ResFechaInicio),
            ResFechaFin = ParseDateTime(request.ResFechaFin),
            ResPrecioPorDia = request.HasResPrecioPorDia ? (decimal)request.ResPrecioPorDia : null,
            ResObservacion = NullIfEmpty(request.ResObservacion),
            ResCreadoPorUsuario = FirstNonEmpty(request.ResCreadoPorUsuario, auth?.Usuario, "sistema")
        };
    }

    public static ActualizarReservaRequest ToActualizarDto(ActualizarReservaInternoRequest request)
    {
        var auth = request.Auth;
        return new ActualizarReservaRequest
        {
            IdReserva = request.IdReserva,
            ResFechaInicio = ParseDateTime(request.ResFechaInicio),
            ResFechaFin = ParseDateTime(request.ResFechaFin),
            ResPrecioPorDia = (decimal)request.ResPrecioPorDia,
            ResEstado = request.ResEstado,
            ResObservacion = NullIfEmpty(request.ResObservacion),
            ResModificadoPorUsuario = FirstNonEmpty(request.ResModificadoPorUsuario, auth?.Usuario),
            ResModificadoDesde = NullIfEmpty(request.ResModificadoDesde)
        };
    }

    public static ReservaFiltroRequest ToFiltroDto(ReservaFiltroGrpc? filtro)
    {
        if (filtro is null)
            return new ReservaFiltroRequest();

        return new ReservaFiltroRequest
        {
            ResIdCliente = filtro.HasResIdCliente ? filtro.ResIdCliente : null,
            ResIdVehiculo = filtro.HasResIdVehiculo ? filtro.ResIdVehiculo : null,
            ResEstado = NullIfEmpty(filtro.ResEstado),
            FechaDesde = ParseNullableDateTime(filtro.FechaDesde),
            FechaHasta = ParseNullableDateTime(filtro.FechaHasta),
            ResCreadoPorUsuario = NullIfEmpty(filtro.ResCreadoPorUsuario),
            PageNumber = filtro.PageNumber > 0 ? filtro.PageNumber : 1,
            PageSize = filtro.PageSize > 0 ? filtro.PageSize : 10
        };
    }

    public static ReprogramarReservaRequest ToReprogramarDto(ReprogramarReservaInternoRequest request)
    {
        var auth = request.Auth;
        return new ReprogramarReservaRequest
        {
            ResFechaInicio = ParseDateTime(request.ResFechaInicio),
            ResFechaFin = ParseDateTime(request.ResFechaFin),
            ResObservacion = NullIfEmpty(request.ResObservacion),
            ResModificadoPorUsuario = FirstNonEmpty(request.ResModificadoPorUsuario, auth?.Usuario)
        };
    }

    public static ReservaPayloadGrpc ToPayload(ReservaResponse response)
    {
        var payload = new ReservaPayloadGrpc
        {
            IdReserva = response.IdReserva,
            ResGuid = response.ResGuid.ToString(),
            ResIdCliente = response.ResIdCliente,
            ResIdVehiculo = response.ResIdVehiculo,
            ResFechaInicio = FormatDateTime(response.ResFechaInicio),
            ResFechaFin = FormatDateTime(response.ResFechaFin),
            ResPrecioPorDia = (double)response.ResPrecioPorDia,
            ResSubtotal = (double)response.ResSubtotal,
            ResTotalExtra = (double)response.ResTotalExtra,
            ResTotal = (double)response.ResTotal,
            ResEstado = response.ResEstado,
            ResObservacion = response.ResObservacion ?? string.Empty,
            ResFechaRegistroUtc = FormatDateTime(response.ResFechaRegistroUtc),
            ResCreadoPorUsuario = response.ResCreadoPorUsuario ?? string.Empty,
            ResNumeroPublico = response.ResNumeroPublico,
            ResExpiracionPendienteUtc = response.ResExpiracionPendienteUtc.HasValue
                ? FormatDateTime(response.ResExpiracionPendienteUtc.Value)
                : string.Empty,
            DiasAlquiler = response.DiasAlquiler
        };

        if (response.Cliente is not null)
        {
            payload.Cliente = new ReservaClienteDetalleGrpc
            {
                IdCliente = response.Cliente.IdCliente,
                NombreCompleto = response.Cliente.NombreCompleto,
                TipoIdentificacion = response.Cliente.TipoIdentificacion,
                NumeroIdentificacion = response.Cliente.NumeroIdentificacion,
                CorreoElectronico = response.Cliente.CorreoElectronico,
                Telefono = response.Cliente.Telefono
            };
        }

        if (response.Vehiculo is not null)
        {
            payload.Vehiculo = new ReservaVehiculoDetalleGrpc
            {
                IdVehiculo = response.Vehiculo.IdVehiculo,
                CodigoInternoVehiculo = response.Vehiculo.CodigoInternoVehiculo,
                PlacaVehiculo = response.Vehiculo.PlacaVehiculo,
                ModeloVehiculo = response.Vehiculo.ModeloVehiculo,
                NombreMarca = response.Vehiculo.NombreMarca ?? string.Empty,
                NombreCategoria = response.Vehiculo.NombreCategoria ?? string.Empty,
                NombreLocalizacion = response.Vehiculo.NombreLocalizacion ?? string.Empty,
                PrecioBaseDia = (double)response.Vehiculo.PrecioBaseDia,
                EstadoVehiculo = response.Vehiculo.EstadoVehiculo
            };
        }

        foreach (var extra in response.Extras)
        {
            payload.Extras.Add(new ReservaExtraDetalleGrpc
            {
                IdReservaXExtra = extra.IdReservaXExtra,
                IdExtra = extra.IdExtra,
                NombreExtra = extra.NombreExtra ?? string.Empty,
                Cantidad = extra.Cantidad,
                PrecioPorDia = (double)extra.PrecioPorDia,
                Total = (double)extra.Total
            });
        }

        foreach (var conductor in response.Conductores)
        {
            payload.Conductores.Add(new ReservaConductorDetalleGrpc
            {
                IdConductor = conductor.IdConductor,
                CodigoConductor = conductor.CodigoConductor,
                NombreCompleto = conductor.NombreCompleto,
                NumeroLicencia = conductor.NumeroLicencia,
                FechaVencimientoLicencia = conductor.FechaVencimientoLicencia.ToString(DateOnlyFormat),
                RxcEsPrincipal = conductor.RxcEsPrincipal
            });
        }

        return payload;
    }

    public static ReservaPagedPayloadGrpc ToPagedPayload(BusinessPagedResult<ReservaResponse> page)
    {
        var payload = new ReservaPagedPayloadGrpc
        {
            PageNumber = page.PageNumber,
            PageSize = page.PageSize,
            TotalRecords = (int)page.TotalRecords
        };

        foreach (var item in page.Items)
            payload.Items.Add(ToPayload(item));

        return payload;
    }

    public static OperationResultPayloadGrpc ToOperationPayload(OperationResult result) =>
        new()
        {
            Success = result.Success,
            Message = result.Message,
            Errors = { result.Errors }
        };

    public static ConfirmarReservaOutcomePayloadGrpc ToConfirmarPayload(ConfirmarReservaOutcome outcome)
    {
        var payload = new ConfirmarReservaOutcomePayloadGrpc
        {
            Exito = outcome.Exito,
            Mensaje = outcome.Mensaje,
            NumeroFactura = outcome.NumeroFactura ?? string.Empty,
            Errores = { outcome.Errores }
        };

        if (outcome.IdFactura.HasValue)
        {
            payload.IdFactura = outcome.IdFactura.Value;
            payload.HasIdFactura = true;
        }

        return payload;
    }

    public static string Usuario(ReservasInternoAuthContext? auth) =>
        FirstNonEmpty(auth?.Usuario, "sistema");

    public static bool EsAdmin(ReservasInternoAuthContext? auth) => auth?.EsAdmin ?? false;

    public static bool EsVendedor(ReservasInternoAuthContext? auth) => auth?.EsVendedor ?? false;

    private static DateTime ParseDateTime(string value) =>
        DateTime.Parse(value, null, System.Globalization.DateTimeStyles.RoundtripKind);

    private static DateTime? ParseNullableDateTime(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : ParseDateTime(value);

    private static string FormatDateTime(DateTime value) =>
        value.ToUniversalTime().ToString(DateTimeFormat);

    private static string? NullIfEmpty(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;

    private static string FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value;
        }

        return string.Empty;
    }
}
