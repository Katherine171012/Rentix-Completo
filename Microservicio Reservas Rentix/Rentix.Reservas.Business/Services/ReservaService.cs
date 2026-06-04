using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Mappers;
using Rentix.Reservas.DataAccess.Helpers;
using Rentix.Reservas.Business.Models.Settings;
using Rentix.Reservas.Business.Validators;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Services;

public class ReservaService : IReservaService
{
    private readonly IReservaDataService _reservas;
    private readonly IFacturaDataService _facturas;
    private readonly IReservaConductorDataService _conductores;
    private readonly IReservaExtraDataService _extras;
    private readonly ReservasLegacyOptions _opt;
    private readonly ILogger<ReservaService> _logger;

    public ReservaService(
        IReservaDataService reservas,
        IFacturaDataService facturas,
        IReservaConductorDataService conductores,
        IReservaExtraDataService extras,
        IOptions<ReservasLegacyOptions> options,
        ILogger<ReservaService> logger)
    {
        _reservas = reservas;
        _facturas = facturas;
        _conductores = conductores;
        _extras = extras;
        _opt = options.Value;
        _logger = logger;
    }

    public async Task<ReservaResponse> CrearReservaAsync(CrearReservaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReservaValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear reserva", errors);

        if (_opt.IdLocalizacionRecogidaPorDefecto <= 0 || _opt.IdLocalizacionDevolucionPorDefecto <= 0)
            throw new BusinessException("Configure 'ReservasLegacy:IdLocalizacionRecogidaPorDefecto' y 'IdLocalizacionDevolucionPorDefecto' en appsettings.");

        if (request.ResFechaFin <= request.ResFechaInicio)
            throw new ValidationException("La fecha de fin debe ser mayor a la fecha de inicio.", Array.Empty<string>());

        var fechaInicio = DateTimeUtcHelper.EnsureUtc(request.ResFechaInicio);
        var fechaFin = DateTimeUtcHelper.EnsureUtc(request.ResFechaFin);

        var disponible = await _reservas.VerificarDisponibilidadVehiculoAsync(
            request.ResIdVehiculo, fechaInicio, fechaFin, null, cancellationToken);
        if (!disponible)
            throw new ConflictException("El vehículo no está disponible en las fechas solicitadas.");

        var dias = Math.Max(1, (int)Math.Ceiling((request.ResFechaFin - request.ResFechaInicio).TotalDays));
        var precio = request.ResPrecioPorDia is > 0 ? request.ResPrecioPorDia.Value : 1m;
        var subtotal = Math.Round(precio * dias, 2, MidpointRounding.AwayFromZero);
        var ivaPct = _opt.ImpuestoPorcentajeConfirmar <= 0 ? 15m : _opt.ImpuestoPorcentajeConfirmar;
        var iva = Math.Round(subtotal * (ivaPct / 100m), 2, MidpointRounding.AwayFromZero);
        var total = subtotal + iva;
        var codigo = await _reservas.GenerarCodigoReservaBookingAsync(cancellationToken);

        var dm = ReservaMapper.ToDataModel(
            request,
            _opt.IdLocalizacionRecogidaPorDefecto,
            _opt.IdLocalizacionDevolucionPorDefecto,
            _opt.OrigenCanalReservaDefault,
            _opt.ServicioOrigenDefault,
            _opt.EdadConductorPorDefecto,
            codigo,
            precio,
            dias,
            subtotal,
            iva,
            total);

        _logger.LogInformation(
            "CrearReserva V1: cliente={ResIdCliente} vehiculo={ResIdVehiculo} inicio={ResFechaInicio:o} fin={ResFechaFin:o} locRec={IdLocRec} locDev={IdLocDev}",
            request.ResIdCliente,
            request.ResIdVehiculo,
            dm.FechaInicio,
            dm.FechaFin,
            dm.IdLocalizacionRecogida,
            dm.IdLocalizacionDevolucion);

        var created = await _reservas.CrearAsync(dm, cancellationToken);
        var extraSum = await _extras.SumarSubtotalExtrasPorReservaAsync(created.IdReserva, cancellationToken);
        return ReservaMapper.ToResponse(created, extraSum);
    }

    public async Task<OperationResult> ActualizarReservaAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default)
    {
        var actual = await _reservas.ObtenerPorIdAsync(request.IdReserva, cancellationToken)
            ?? throw new NotFoundException($"Reserva con ID {request.IdReserva} no encontrada.");

        var dias = Math.Max(1, (int)Math.Ceiling((request.ResFechaFin - request.ResFechaInicio).TotalDays));
        var subtotal = Math.Round(request.ResPrecioPorDia * dias, 2, MidpointRounding.AwayFromZero);
        var ivaPct = _opt.ImpuestoPorcentajeConfirmar <= 0 ? 15m : _opt.ImpuestoPorcentajeConfirmar;
        var iva = Math.Round(subtotal * (ivaPct / 100m), 2, MidpointRounding.AwayFromZero);

        var fechaInicio = DateTimeUtcHelper.EnsureUtc(request.ResFechaInicio);
        var fechaFin = DateTimeUtcHelper.EnsureUtc(request.ResFechaFin);
        actual.FechaInicio = fechaInicio;
        actual.FechaFin = fechaFin;
        actual.FechaHoraRecogida = fechaInicio;
        actual.FechaHoraDevolucion = fechaFin;
        actual.FechaRecogida = DateOnly.FromDateTime(fechaInicio);
        actual.FechaDevolucion = DateOnly.FromDateTime(fechaFin);
        actual.HoraRecogida = TimeOnly.FromDateTime(fechaInicio);
        actual.HoraDevolucion = TimeOnly.FromDateTime(fechaFin);
        actual.CantidadDiasReserva = dias;
        actual.SubtotalReserva = subtotal;
        actual.ValorIva = iva;
        actual.TotalReserva = subtotal + iva;
        actual.EstadoReserva = ReservaMapper.MapEstadoEntradaAdministrativa(request.ResEstado);
        actual.ObservacionesReserva = request.ResObservacion;
        actual.ModificadoPorUsuario = request.ResModificadoPorUsuario;
        actual.ModificacionIp = request.ResModificadoDesde;

        await _reservas.ActualizarAsync(actual, cancellationToken);
        return OperationResult.Ok("Reserva actualizada exitosamente.");
    }

    public async Task<ReservaResponse?> ObtenerPorIdAsync(int idReserva, string? usuario, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var m = await _reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        if (m is null) return null;
        if (!esAdministrador && !string.IsNullOrWhiteSpace(usuario) &&
            !string.Equals(m.CreadoPorUsuario, usuario, StringComparison.OrdinalIgnoreCase))
            return null;
        var extraSum = await _extras.SumarSubtotalExtrasPorReservaAsync(idReserva, cancellationToken);
        return ReservaMapper.ToResponse(m, extraSum);
    }

    public async Task<IEnumerable<ReservaResponse>> ListarReservasAsync(string? usuarioFiltroVendedor, bool esAdministrador, CancellationToken cancellationToken = default)
    {
        var p = await _reservas.BuscarPaginadoAsync(
            null, null, null, null, null,
            esAdministrador ? null : usuarioFiltroVendedor,
            1, 5000, cancellationToken);
        var list = new List<ReservaResponse>();
        foreach (var m in p.Items)
        {
            var sum = await _extras.SumarSubtotalExtrasPorReservaAsync(m.IdReserva, cancellationToken);
            list.Add(ReservaMapper.ToResponse(m, sum));
        }

        return list;
    }

    public async Task<BusinessPagedResult<ReservaResponse>> BuscarReservasAsync(ReservaFiltroRequest filtro, CancellationToken cancellationToken = default)
    {
        var p = await _reservas.BuscarPaginadoAsync(
            filtro.ResIdCliente,
            filtro.ResIdVehiculo,
            filtro.ResEstado,
            filtro.FechaDesde,
            filtro.FechaHasta,
            filtro.ResCreadoPorUsuario,
            filtro.PageNumber,
            filtro.PageSize,
            cancellationToken);
        var items = new List<ReservaResponse>();
        foreach (var m in p.Items)
        {
            var sum = await _extras.SumarSubtotalExtrasPorReservaAsync(m.IdReserva, cancellationToken);
            items.Add(ReservaMapper.ToResponse(m, sum));
        }

        return new BusinessPagedResult<ReservaResponse>
        {
            Items = items,
            PageNumber = p.PageNumber,
            PageSize = p.PageSize,
            TotalRecords = p.TotalRecords
        };
    }

    public async Task<ConfirmarReservaOutcome> ConfirmarReservaAsync(
        int idReserva,
        string usuario,
        bool esAdministrador,
        bool esVendedor,
        CancellationToken cancellationToken = default)
    {
        var m = await _reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        if (m is null) return ConfirmarReservaOutcome.Fail("Reserva no encontrada.");
        if (!string.Equals(m.EstadoReserva, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
            return ConfirmarReservaOutcome.Fail($"No se puede confirmar una reserva en estado {m.EstadoReserva}.");

        var principal = await _conductores.ObtenerPrincipalActivoPorReservaAsync(idReserva, cancellationToken);
        if (principal is null)
            return ConfirmarReservaOutcome.Fail("Debe asignarse un conductor principal antes de confirmar.");

        var existente = await _facturas.ObtenerPrimeraPorReservaAsync(idReserva, cancellationToken);
        if (existente is not null)
            return ConfirmarReservaOutcome.Fail("La reserva ya tiene una factura asociada.");

        var ivaPct = _opt.ImpuestoPorcentajeConfirmar <= 0 ? 15m : _opt.ImpuestoPorcentajeConfirmar;
        var extraSum = await _extras.SumarSubtotalExtrasPorReservaAsync(idReserva, cancellationToken);
        var baseImponible = m.SubtotalReserva + extraSum;
        var imp = Math.Round(baseImponible * (ivaPct / 100m), 2, MidpointRounding.AwayFromZero);
        var totalFac = baseImponible + imp;
        var numero = $"F-{DateTime.UtcNow:yyyyMMddHHmmss}-{idReserva}";

        var fac = new FacturaDataModel
        {
            IdCliente = m.IdCliente,
            IdReserva = idReserva,
            NumeroFactura = numero,
            Subtotal = baseImponible,
            ValorIva = imp,
            Total = totalFac,
            Estado = FacturaEstados.Abierta,
            ServicioOrigen = _opt.ServicioOrigenDefault,
            CreadoPorUsuario = usuario
        };

        var creada = await _facturas.CrearAsync(fac, cancellationToken);
        await _reservas.MarcarConfirmadaAsync(idReserva, usuario, cancellationToken);
        return ConfirmarReservaOutcome.Ok(creada.IdFactura, creada.NumeroFactura, "Reserva confirmada.");
    }

    public async Task<OperationResult> CancelarReservaAsync(
        int idReserva,
        string usuario,
        bool esAdministrador,
        bool esVendedor,
        CancellationToken cancellationToken = default)
    {
        var m = await _reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        if (m is null) return OperationResult.Fail("Reserva no encontrada.");
        if (string.Equals(m.EstadoReserva, ReservaEstados.Cancelada, StringComparison.OrdinalIgnoreCase))
            return OperationResult.Fail("La reserva ya está cancelada.");
        await _reservas.MarcarCanceladaAsync(idReserva, usuario, null, cancellationToken);
        return OperationResult.Ok("Reserva cancelada.");
    }

    public async Task<OperationResult> ReprogramarReservaAsync(int idReserva, ReprogramarReservaRequest request, string usuario, CancellationToken cancellationToken = default)
    {
        if (request.ResFechaFin <= request.ResFechaInicio)
            return OperationResult.Fail("La fecha de fin debe ser mayor a la fecha de inicio.");
        await _reservas.ReprogramarFechasAsync(idReserva, request.ResFechaInicio, request.ResFechaFin, request.ResObservacion, usuario, cancellationToken);
        return OperationResult.Ok("Reserva reprogramada.");
    }

    public async Task<OperationResult> IniciarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
    {
        var m = await _reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        if (m is null) return OperationResult.Fail("Reserva no encontrada.");
        if (!string.Equals(m.EstadoReserva, ReservaEstados.Confirmada, StringComparison.OrdinalIgnoreCase))
            return OperationResult.Fail("Solo se puede iniciar una reserva confirmada.");
        await _reservas.MarcarEmitidaAsync(idReserva, usuario, cancellationToken);
        return OperationResult.Ok("Reserva iniciada.");
    }

    public async Task<OperationResult> FinalizarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
    {
        var m = await _reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        if (m is null) return OperationResult.Fail("Reserva no encontrada.");
        if (!string.Equals(m.EstadoReserva, ReservaEstados.Confirmada, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(m.EstadoReserva, ReservaEstados.Emitida, StringComparison.OrdinalIgnoreCase))
            return OperationResult.Fail("Solo se puede finalizar una reserva confirmada o en curso.");
        await _reservas.MarcarFinalizadaAsync(idReserva, usuario, cancellationToken);
        return OperationResult.Ok("Reserva finalizada.");
    }
}
