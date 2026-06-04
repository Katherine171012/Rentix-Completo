using Middleware.Rentix.Interno.Business.DTOs.Reservas;
using Middleware.Rentix.Interno.Business.Models.Common;
using Rentix.Grpc.ReservasInterno;

namespace Middleware.Rentix.Interno.Api.Grpc;

internal static class ReservasInternoGrpcMapper
{
    private const string DateTimeFormat = "O";
    private const string DateOnlyFormat = "yyyy-MM-dd";

    public static CrearReservaInternoRequest ToCrearRequest(
        ReservasInternoAuthContext auth,
        CrearReservaRequest request)
    {
        var proto = new CrearReservaInternoRequest
        {
            Auth = auth,
            ResIdCliente = request.ResIdCliente,
            ResIdVehiculo = request.ResIdVehiculo,
            ResFechaInicio = FormatDateTime(request.ResFechaInicio),
            ResFechaFin = FormatDateTime(request.ResFechaFin),
            ResObservacion = request.ResObservacion ?? string.Empty,
            ResCreadoPorUsuario = request.ResCreadoPorUsuario ?? string.Empty
        };

        if (request.ResPrecioPorDia.HasValue)
        {
            proto.HasResPrecioPorDia = true;
            proto.ResPrecioPorDia = (double)request.ResPrecioPorDia.Value;
        }

        return proto;
    }

    public static ActualizarReservaInternoRequest ToActualizarRequest(
        ReservasInternoAuthContext auth,
        int idReserva,
        ActualizarReservaRequest request) =>
        new()
        {
            Auth = auth,
            IdReserva = idReserva,
            ResFechaInicio = FormatDateTime(request.ResFechaInicio),
            ResFechaFin = FormatDateTime(request.ResFechaFin),
            ResPrecioPorDia = (double)request.ResPrecioPorDia,
            ResEstado = request.ResEstado,
            ResObservacion = request.ResObservacion ?? string.Empty,
            ResModificadoPorUsuario = request.ResModificadoPorUsuario ?? string.Empty,
            ResModificadoDesde = request.ResModificadoDesde ?? string.Empty
        };

    public static BuscarReservasInternoRequest ToBuscarRequest(
        ReservasInternoAuthContext auth,
        ReservaFiltroRequest request) =>
        new()
        {
            Auth = auth,
            Filtro = ToFiltroProto(request)
        };

    public static ReprogramarReservaInternoRequest ToReprogramarRequest(
        ReservasInternoAuthContext auth,
        int idReserva,
        ReprogramarReservaRequest request) =>
        new()
        {
            Auth = auth,
            IdReserva = idReserva,
            ResFechaInicio = FormatDateTime(request.ResFechaInicio),
            ResFechaFin = FormatDateTime(request.ResFechaFin),
            ResObservacion = request.ResObservacion ?? string.Empty,
            ResModificadoPorUsuario = request.ResModificadoPorUsuario ?? string.Empty
        };

    public static ReservaFiltroGrpc ToFiltroProto(ReservaFiltroRequest request)
    {
        var filtro = new ReservaFiltroGrpc
        {
            ResEstado = request.ResEstado ?? string.Empty,
            ResCreadoPorUsuario = request.ResCreadoPorUsuario ?? string.Empty,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        if (request.ResIdCliente.HasValue)
        {
            filtro.HasResIdCliente = true;
            filtro.ResIdCliente = request.ResIdCliente.Value;
        }

        if (request.ResIdVehiculo.HasValue)
        {
            filtro.HasResIdVehiculo = true;
            filtro.ResIdVehiculo = request.ResIdVehiculo.Value;
        }

        if (request.FechaDesde.HasValue)
            filtro.FechaDesde = FormatDateTime(request.FechaDesde.Value);

        if (request.FechaHasta.HasValue)
            filtro.FechaHasta = FormatDateTime(request.FechaHasta.Value);

        return filtro;
    }

    public static ReservaResponse ToReservaDto(ReservaPayloadGrpc payload) =>
        new()
        {
            IdReserva = payload.IdReserva,
            ResGuid = Guid.Parse(payload.ResGuid),
            ResIdCliente = payload.ResIdCliente,
            ResIdVehiculo = payload.ResIdVehiculo,
            ResFechaInicio = ParseDateTime(payload.ResFechaInicio),
            ResFechaFin = ParseDateTime(payload.ResFechaFin),
            ResPrecioPorDia = (decimal)payload.ResPrecioPorDia,
            ResSubtotal = (decimal)payload.ResSubtotal,
            ResTotalExtra = (decimal)payload.ResTotalExtra,
            ResTotal = (decimal)payload.ResTotal,
            ResEstado = payload.ResEstado,
            ResObservacion = NullIfEmpty(payload.ResObservacion),
            ResFechaRegistroUtc = ParseDateTime(payload.ResFechaRegistroUtc),
            ResCreadoPorUsuario = NullIfEmpty(payload.ResCreadoPorUsuario),
            ResNumeroPublico = payload.ResNumeroPublico,
            ResExpiracionPendienteUtc = string.IsNullOrWhiteSpace(payload.ResExpiracionPendienteUtc)
                ? null
                : ParseDateTime(payload.ResExpiracionPendienteUtc),
            DiasAlquiler = payload.DiasAlquiler,
            Cliente = payload.Cliente is null ? null : ToClienteDto(payload.Cliente),
            Vehiculo = payload.Vehiculo is null ? null : ToVehiculoDto(payload.Vehiculo),
            Extras = payload.Extras.Select(ToExtraDto).ToList(),
            Conductores = payload.Conductores.Select(ToConductorDto).ToList()
        };

    public static BusinessPagedResult<ReservaResponse> ToPagedDto(ReservaPagedPayloadGrpc payload) =>
        new()
        {
            Items = payload.Items.Select(ToReservaDto).ToList(),
            PageNumber = payload.PageNumber,
            PageSize = payload.PageSize,
            TotalRecords = payload.TotalRecords
        };

    public static OperationResult ToOperationDto(OperationResultPayloadGrpc payload) =>
        new()
        {
            Success = payload.Success,
            Message = payload.Message,
            Errors = payload.Errors.ToList()
        };

    public static ConfirmarReservaOutcome ToConfirmarDto(ConfirmarReservaOutcomePayloadGrpc payload) =>
        new()
        {
            Exito = payload.Exito,
            Mensaje = payload.Mensaje,
            IdFactura = payload.HasIdFactura ? payload.IdFactura : null,
            NumeroFactura = NullIfEmpty(payload.NumeroFactura),
            Errores = payload.Errores.ToList()
        };

    private static ReservaClienteDetalleResponse ToClienteDto(ReservaClienteDetalleGrpc payload) =>
        new()
        {
            IdCliente = payload.IdCliente,
            NombreCompleto = payload.NombreCompleto,
            TipoIdentificacion = payload.TipoIdentificacion,
            NumeroIdentificacion = payload.NumeroIdentificacion,
            CorreoElectronico = payload.CorreoElectronico,
            Telefono = payload.Telefono
        };

    private static ReservaVehiculoDetalleResponse ToVehiculoDto(ReservaVehiculoDetalleGrpc payload) =>
        new()
        {
            IdVehiculo = payload.IdVehiculo,
            CodigoInternoVehiculo = payload.CodigoInternoVehiculo,
            PlacaVehiculo = payload.PlacaVehiculo,
            ModeloVehiculo = payload.ModeloVehiculo,
            NombreMarca = NullIfEmpty(payload.NombreMarca),
            NombreCategoria = NullIfEmpty(payload.NombreCategoria),
            NombreLocalizacion = NullIfEmpty(payload.NombreLocalizacion),
            PrecioBaseDia = (decimal)payload.PrecioBaseDia,
            EstadoVehiculo = payload.EstadoVehiculo
        };

    private static ReservaExtraDetalleResponse ToExtraDto(ReservaExtraDetalleGrpc payload) =>
        new()
        {
            IdReservaXExtra = payload.IdReservaXExtra,
            IdExtra = payload.IdExtra,
            NombreExtra = NullIfEmpty(payload.NombreExtra),
            Cantidad = payload.Cantidad,
            PrecioPorDia = (decimal)payload.PrecioPorDia,
            Total = (decimal)payload.Total
        };

    private static ReservaConductorDetalleResponse ToConductorDto(ReservaConductorDetalleGrpc payload) =>
        new()
        {
            IdConductor = payload.IdConductor,
            CodigoConductor = payload.CodigoConductor,
            NombreCompleto = payload.NombreCompleto,
            NumeroLicencia = payload.NumeroLicencia,
            FechaVencimientoLicencia = DateOnly.ParseExact(payload.FechaVencimientoLicencia, DateOnlyFormat),
            RxcEsPrincipal = payload.RxcEsPrincipal
        };

    private static string FormatDateTime(DateTime value) => value.ToUniversalTime().ToString(DateTimeFormat);

    private static DateTime ParseDateTime(string value) =>
        DateTime.Parse(value, null, System.Globalization.DateTimeStyles.RoundtripKind);

    private static string? NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
