using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Rentix.Reservas.Business.Constants;
using Rentix.Reservas.Business.Mappers;
using Rentix.Reservas.DataAccess.Context;
using Rentix.Reservas.Business.DTOs.Booking;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Integrations;
using Rentix.Reservas.Business.Helpers;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Models.Settings;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Services;

public sealed class BookingReservaService : IBookingReservaService
{
    private const string CanalBooking = "BOOKING";
    private const string ServicioBooking = "BOOKING_V2";

    private readonly IReservaDataService _reservas;
    private readonly IReservaConductorDataService _reservaConductores;
    private readonly IReservaExtraDataService _reservaExtras;
    private readonly IBookingIntegracionesService _integraciones;
    private readonly IFacturaDataService _facturas;
    private readonly BookingIntegrationsOptions _integrations;
    private readonly RentixReservasDbContext _db;
    private readonly ILogger<BookingReservaService> _logger;

    public BookingReservaService(
        IReservaDataService reservas,
        IReservaConductorDataService reservaConductores,
        IReservaExtraDataService reservaExtras,
        IFacturaDataService facturas,
        IBookingIntegracionesService integraciones,
        IOptions<BookingIntegrationsOptions> integrations,
        RentixReservasDbContext db,
        ILogger<BookingReservaService> logger)
    {
        _reservas = reservas;
        _reservaConductores = reservaConductores;
        _reservaExtras = reservaExtras;
        _facturas = facturas;
        _integraciones = integraciones;
        _integrations = integrations.Value;
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// E3: disponibilidad real en calendario (solape con reservas PEN/CON/EMI). Obligatorio antes de E8.
    /// El campo <c>disponible</c> de E1 (Cat?logo) no sustituye esta verificaci?n.
    /// </summary>
    public async Task<BookingDisponibilidadDataDto> VerificarDisponibilidadAsync(
        int idVehiculo,
        int idLocalizacion,
        string fechaRecogida,
        string fechaDevolucion,
        CancellationToken cancellationToken = default)
    {
        if (idVehiculo <= 0 || idLocalizacion <= 0)
            throw new BookingValidationException("Par?metros de fecha inv?lidos", esFechasInvalidas: false);

        if (string.IsNullOrWhiteSpace(fechaRecogida) || string.IsNullOrWhiteSpace(fechaDevolucion))
            throw new BookingValidationException("Par?metros de fecha inv?lidos", esFechasInvalidas: false);

        if (!TryParseFechaIso(fechaRecogida, out var inicio) || !TryParseFechaIso(fechaDevolucion, out var fin))
            throw new BookingValidationException("Fechas Inv?lidas", esFechasInvalidas: true);

        if (fin <= inicio)
            throw new BookingValidationException("Fechas Inv?lidas", esFechasInvalidas: true);

        _logger.LogInformation(
            "Booking E3 disponibilidad: vehiculo={IdVehiculo} loc={IdLocalizacion} {Inicio} -> {Fin}",
            idVehiculo,
            idLocalizacion,
            inicio,
            fin);

        var disponible = await DatabaseOperationHelper.ExecuteValidationQueryAsync(
            _logger,
            "verificar disponibilidad vehículo",
            ct => _reservas.VerificarDisponibilidadVehiculoAsync(idVehiculo, inicio, fin, null, ct),
            cancellationToken);

        return new BookingDisponibilidadDataDto
        {
            IdVehiculo = idVehiculo,
            IdLocalizacion = idLocalizacion,
            Disponibilidad = new BookingDisponibilidadRangoDto
            {
                FechaRecogida = FormatearFechaIsoZ(inicio),
                FechaDevolucion = FormatearFechaIsoZ(fin),
                Disponible = disponible
            }
        };
    }

    public async Task<BookingCrearReservaDataDto> CrearReservaBookingAsync(
        BookingCrearReservaRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ValidarCrearRequest(request);

        var fechaInicio = CombinarFechaHora(request.FechaInicio, request.HoraInicio);
        var fechaFin = CombinarFechaHora(request.FechaFin, request.HoraFin);
        if (fechaFin <= fechaInicio)
            throw new ValidationException("Error de validaci?n de negocio", new[] { "fechaFin debe ser posterior a fechaInicio." });

        var disponible = await _reservas.VerificarDisponibilidadVehiculoAsync(
            request.IdVehiculo, fechaInicio, fechaFin, null, cancellationToken);
        if (!disponible)
            throw new ConflictException("El veh?culo ya no est? disponible para esas fechas");

        var vehiculo = await _integraciones.ObtenerVehiculoAsync(request.IdVehiculo, cancellationToken)
            ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "idVehiculo no encontrado en cat?logo." });

        if (vehiculo.PrecioBaseDia <= 0)
            throw new ValidationException("Error de validaci?n de negocio", new[] { "El veh?culo no tiene precio base configurado." });

        var idCliente = await _integraciones.ObtenerOCrearClienteAsync(
            new BookingClienteUpsertDto
            {
                Nombres = request.Cliente.Nombres.Trim(),
                Apellidos = request.Cliente.Apellidos.Trim(),
                TipoIdentificacion = request.Cliente.TipoIdentificacion.Trim().ToUpperInvariant(),
                NumeroIdentificacion = request.Cliente.NumeroIdentificacion.Trim(),
                Correo = request.Cliente.Correo.Trim(),
                Telefono = request.Cliente.Telefono.Trim()
            },
            cancellationToken);

        var conductoresIds = new List<(int IdConductor, bool EsPrincipal)>();
        foreach (var c in request.Conductores)
        {
            if (!DateOnly.TryParse(c.FechaVencimientoLicencia, out var vencLic))
                throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "fechaVencimientoLicencia inv?lida." });

            if (vencLic < DateOnly.FromDateTime(fechaFin))
                throw new ValidationException("Error de validaci?n de negocio", new[] { "fechaVencimientoLicencia no puede ser anterior a fechaFin." });

            var idConductor = await _integraciones.ObtenerOCrearConductorAsync(
                new BookingConductorUpsertDto
                {
                    Nombres = c.Nombres.Trim(),
                    Apellidos = c.Apellidos.Trim(),
                    TipoIdentificacion = c.TipoIdentificacion.Trim().ToUpperInvariant(),
                    NumeroIdentificacion = c.NumeroIdentificacion.Trim(),
                    Correo = c.Correo.Trim(),
                    Telefono = c.Telefono.Trim(),
                    FechaVencimientoLicencia = vencLic,
                    EdadConductor = (short)c.EdadConductor
                },
                cancellationToken);
            conductoresIds.Add((idConductor, c.EsPrincipal));
        }

        var principal = conductoresIds.FirstOrDefault(x => x.EsPrincipal);
        if (principal.IdConductor == 0)
            throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "Debe existir un conductor con esPrincipal=true." });

        var dias = Math.Max(1, (fechaFin.Date - fechaInicio.Date).Days + 1);
        var subtotalVehiculo = Math.Round(vehiculo.PrecioBaseDia * dias, 2, MidpointRounding.AwayFromZero);
        var subtotalExtras = await CalcularSubtotalExtrasAsync(request.Extras, cancellationToken);
        var subtotal = subtotalVehiculo + subtotalExtras;
        var ivaPct = _integrations.IvaPorcentaje <= 0 ? 15m : _integrations.IvaPorcentaje;
        var iva = Math.Round(subtotal * (ivaPct / 100m), 2, MidpointRounding.AwayFromZero);
        var total = subtotal + iva;

        var codigo = await _reservas.GenerarCodigoReservaBookingAsync(cancellationToken);
        var ahora = DateTime.UtcNow;

        var reservaModel = new ReservaDataModel
        {
            GuidReserva = Guid.NewGuid(),
            CodigoReserva = codigo,
            IdCliente = idCliente,
            IdVehiculo = request.IdVehiculo,
            IdLocalizacionRecogida = request.IdLocalizacionRecogida,
            IdLocalizacionDevolucion = request.IdLocalizacionDevolucion,
            FechaReservaUtc = ahora,
            FechaRecogida = DateOnly.FromDateTime(fechaInicio),
            HoraRecogida = TimeOnly.FromDateTime(fechaInicio),
            FechaDevolucion = DateOnly.FromDateTime(fechaFin),
            HoraDevolucion = TimeOnly.FromDateTime(fechaFin),
            FechaHoraRecogida = fechaInicio,
            FechaHoraDevolucion = fechaFin,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            EdadConductorPrincipal = (short)request.Conductores.First(c => c.EsPrincipal).EdadConductor,
            CantidadDiasReserva = dias,
            SubtotalReserva = subtotal,
            ValorIva = iva,
            TotalReserva = total,
            ObservacionesReserva = string.IsNullOrWhiteSpace(request.Observaciones) ? null : request.Observaciones.Trim()[..Math.Min(300, request.Observaciones.Trim().Length)],
            OrigenCanalReserva = CanalBooking,
            EstadoReserva = ReservaEstados.Confirmada,
            FechaConfirmacionUtc = ahora,
            CreadoPorUsuario = ServicioBooking,
            ServicioOrigen = ServicioBooking
        };

        var creada = await _reservas.CrearAsync(reservaModel, cancellationToken);

        foreach (var (idConductor, esPrincipal) in conductoresIds)
        {
            await _reservaConductores.CrearAsync(new ReservaConductorDataModel
            {
                IdReserva = creada.IdReserva,
                IdConductor = idConductor,
                TipoConductor = esPrincipal ? ReservaConductorTipos.Principal : ReservaConductorTipos.Adicional,
                EsPrincipal = esPrincipal,
                CreadoPorUsuario = ServicioBooking,
                OrigenRegistro = ServicioBooking
            }, cancellationToken);
        }

        if (request.Extras is { Count: > 0 })
        {
            foreach (var linea in request.Extras)
            {
                var extra = await _integraciones.ObtenerExtraAsync(linea.IdExtra, cancellationToken)
                    ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { $"Extra {linea.IdExtra} no encontrado." });

                var subLinea = Math.Round(extra.ValorFijo * linea.Cantidad, 2, MidpointRounding.AwayFromZero);
                await _reservaExtras.CrearAsync(new ReservaExtraDataModel
                {
                    IdReserva = creada.IdReserva,
                    IdExtra = linea.IdExtra,
                    Cantidad = linea.Cantidad,
                    ValorUnitarioExtra = extra.ValorFijo,
                    SubtotalExtra = subLinea,
                    CreadoPorUsuario = ServicioBooking,
                    OrigenRegistro = ServicioBooking
                }, cancellationToken);
            }
        }

        var basePath = BookingV2Routes.ReservasBasePath;
        return new BookingCrearReservaDataDto
        {
            CodigoReserva = codigo,
            EstadoReserva = ReservaEstados.Confirmada,
            FechaReservaUtc = FormatearFechaIsoZ(ahora),
            Vehiculo = new BookingVehiculoResumenDto
            {
                IdVehiculo = vehiculo.IdVehiculo,
                CodigoInterno = vehiculo.CodigoInterno,
                Marca = vehiculo.Marca,
                Modelo = vehiculo.Modelo
            },
            FechaInicio = request.FechaInicio,
            FechaFin = request.FechaFin,
            HoraInicio = request.HoraInicio,
            HoraFin = request.HoraFin,
            CantidadDias = dias,
            SubtotalVehiculo = subtotalVehiculo,
            SubtotalExtras = subtotalExtras,
            Subtotal = subtotal,
            Iva = iva,
            Total = total,
            Links = new BookingReservaLinksDto
            {
                Self = new BookingHrefDto { Href = $"{basePath}/{codigo}" },
                Cancelar = new BookingHrefDto { Href = $"{basePath}/{codigo}/cancelar" }
            }
        };
    }

    public async Task<BookingConfirmarReservaResultDto> ConfirmarReservaConFacturacionAsync(
        BookingConfirmarReservaDto request,
        CancellationToken cancellationToken = default)
    {
        ValidarConfirmarRequest(request);

        var fechaInicio = CombinarFechaHora(request.FechaRecogida, request.HoraRecogida);
        var fechaFin = CombinarFechaHora(request.FechaDevolucion, request.HoraDevolucion);
        if (fechaFin <= fechaInicio)
            throw new ValidationException("Error de validaci?n de negocio", new[] { "fechaDevolucion debe ser posterior a fechaRecogida." });

        var disponible = await _reservas.VerificarDisponibilidadVehiculoAsync(
            request.IdVehiculo, fechaInicio, fechaFin, null, cancellationToken);
        if (!disponible)
            throw new ConflictException("El veh?culo ya no est? disponible para esas fechas");

        var vehiculo = await _integraciones.ObtenerVehiculoAsync(request.IdVehiculo, cancellationToken)
            ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "idVehiculo no encontrado en cat?logo." });

        if (vehiculo.PrecioBaseDia <= 0)
            throw new ValidationException("Error de validaci?n de negocio", new[] { "El veh?culo no tiene precio base configurado." });

        var principal = request.Conductores.FirstOrDefault(c => c.EsPrincipal)
            ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "Debe existir un conductor con esPrincipal=true." });

        var conductorPrincipal = await _integraciones.ObtenerConductorAsync(principal.IdConductor, cancellationToken)
            ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "Conductor principal no encontrado." });

        var dias = Math.Max(1, (fechaFin.Date - fechaInicio.Date).Days + 1);
        var subtotalVehiculo = Math.Round(vehiculo.PrecioBaseDia * dias, 2, MidpointRounding.AwayFromZero);
        var subtotalExtras = await CalcularSubtotalExtrasConfirmarAsync(request.Extras, cancellationToken);
        var subtotal = subtotalVehiculo + subtotalExtras;
        var ivaPct = _integrations.IvaPorcentaje <= 0 ? 15m : _integrations.IvaPorcentaje;
        var iva = Math.Round(subtotal * (ivaPct / 100m), 2, MidpointRounding.AwayFromZero);
        var total = subtotal + iva;

        var codigo = string.IsNullOrWhiteSpace(request.CodigoReserva)
            ? await _reservas.GenerarCodigoReservaBookingAsync(cancellationToken)
            : request.CodigoReserva.Trim();

        var ahora = DateTime.UtcNow;
        var servicio = string.IsNullOrWhiteSpace(request.ServicioOrigen) ? ServicioBooking : request.ServicioOrigen.Trim();
        var usuario = string.IsNullOrWhiteSpace(request.CreadoPorUsuario) ? ServicioBooking : request.CreadoPorUsuario.Trim();

        var reservaModel = new ReservaDataModel
        {
            GuidReserva = Guid.NewGuid(),
            CodigoReserva = codigo,
            IdCliente = request.IdCliente,
            IdVehiculo = request.IdVehiculo,
            IdLocalizacionRecogida = request.IdLocalizacionRecogida,
            IdLocalizacionDevolucion = request.IdLocalizacionDevolucion,
            FechaReservaUtc = ahora,
            FechaRecogida = DateOnly.FromDateTime(fechaInicio),
            HoraRecogida = TimeOnly.FromDateTime(fechaInicio),
            FechaDevolucion = DateOnly.FromDateTime(fechaFin),
            HoraDevolucion = TimeOnly.FromDateTime(fechaFin),
            FechaHoraRecogida = fechaInicio,
            FechaHoraDevolucion = fechaFin,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            EdadConductorPrincipal = conductorPrincipal.EdadConductor,
            CantidadDiasReserva = dias,
            SubtotalReserva = subtotal,
            ValorIva = iva,
            TotalReserva = total,
            ObservacionesReserva = string.IsNullOrWhiteSpace(request.Observaciones)
                ? null
                : request.Observaciones.Trim()[..Math.Min(300, request.Observaciones.Trim().Length)],
            OrigenCanalReserva = string.IsNullOrWhiteSpace(request.OrigenCanalReserva) ? CanalBooking : request.OrigenCanalReserva.Trim(),
            EstadoReserva = ReservaEstados.Confirmada,
            FechaConfirmacionUtc = ahora,
            CreadoPorUsuario = usuario,
            ServicioOrigen = servicio
        };

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var creada = await _reservas.CrearAsync(reservaModel, cancellationToken);

            foreach (var c in request.Conductores)
            {
                var esPrincipal = c.EsPrincipal;
                var tipo = string.IsNullOrWhiteSpace(c.TipoConductor)
                    ? (esPrincipal ? ReservaConductorTipos.Principal : ReservaConductorTipos.Adicional)
                    : c.TipoConductor.Trim().ToUpperInvariant();

                await _reservaConductores.CrearAsync(new ReservaConductorDataModel
                {
                    IdReserva = creada.IdReserva,
                    IdConductor = c.IdConductor,
                    TipoConductor = tipo,
                    EsPrincipal = esPrincipal,
                    EstadoReservaConductor = string.IsNullOrWhiteSpace(c.EstadoReservaConductor)
                        ? ReservaConductorEstados.Activo
                        : c.EstadoReservaConductor.Trim().ToUpperInvariant(),
                    CreadoPorUsuario = usuario,
                    OrigenRegistro = servicio
                }, cancellationToken);
            }

            foreach (var linea in request.Extras)
            {
                var extra = await _integraciones.ObtenerExtraAsync(linea.IdExtra, cancellationToken)
                    ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { $"Extra {linea.IdExtra} no encontrado." });

                var subLinea = Math.Round(extra.ValorFijo * linea.Cantidad, 2, MidpointRounding.AwayFromZero);
                await _reservaExtras.CrearAsync(new ReservaExtraDataModel
                {
                    IdReserva = creada.IdReserva,
                    IdExtra = linea.IdExtra,
                    Cantidad = linea.Cantidad,
                    ValorUnitarioExtra = extra.ValorFijo,
                    SubtotalExtra = subLinea,
                    CreadoPorUsuario = usuario,
                    OrigenRegistro = servicio
                }, cancellationToken);
            }

            var numeroFactura = $"F-{DateTime.UtcNow:yyyyMMddHHmmss}-{creada.IdReserva}";
            var factura = await _facturas.CrearAsync(new FacturaDataModel
            {
                IdCliente = request.IdCliente,
                IdReserva = creada.IdReserva,
                NumeroFactura = numeroFactura,
                Subtotal = subtotal,
                ValorIva = iva,
                Total = total,
                Estado = FacturaEstados.Abierta,
                ServicioOrigen = servicio,
                CreadoPorUsuario = usuario,
                OrigenCanalFactura = string.IsNullOrWhiteSpace(request.OrigenCanalReserva) ? CanalBooking : request.OrigenCanalReserva.Trim()
            }, cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            var codigoInterno = string.IsNullOrWhiteSpace(request.CodigoInternoVehiculo)
                ? vehiculo.CodigoInterno
                : request.CodigoInternoVehiculo;
            var marca = string.IsNullOrWhiteSpace(request.NombreMarca) ? vehiculo.Marca : request.NombreMarca;
            var modelo = string.IsNullOrWhiteSpace(request.NombreModelo) ? vehiculo.Modelo : request.NombreModelo;

            return new BookingConfirmarReservaResultDto
            {
                CodigoReserva = codigo,
                EstadoReserva = ReservaEstados.Confirmada,
                FechaReservaUtc = FormatearFechaIsoZ(ahora),
                CantidadDias = dias,
                NumeroFactura = factura.NumeroFactura,
                EstadoFactura = FacturaMapper.MapEstadoSalida(factura.Estado),
                FechaEmisionFactura = FormatearFechaIsoZ(factura.FechaEmision),
                SubtotalVehiculo = subtotalVehiculo,
                SubtotalExtras = subtotalExtras,
                Subtotal = subtotal,
                Iva = iva,
                Total = total,
                CodigoInternoVehiculo = codigoInterno,
                NombreMarca = marca,
                NombreModelo = modelo,
                FechaInicio = request.FechaRecogida,
                FechaFin = request.FechaDevolucion,
                HoraInicio = request.HoraRecogida,
                HoraFin = request.HoraDevolucion
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<BookingConsultaReservaDataDto?> ObtenerPorCodigoAsync(
        string codigoReserva,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigoReserva))
            return null;

        var reserva = await _reservas.ObtenerPorCodigoAsync(codigoReserva.Trim(), cancellationToken);
        if (reserva is null)
            return null;

        var vehiculo = await _integraciones.ObtenerVehiculoAsync(reserva.IdVehiculo, cancellationToken);
        var locRec = await _integraciones.ObtenerLocalizacionAsync(reserva.IdLocalizacionRecogida, cancellationToken);
        var locDev = reserva.IdLocalizacionDevolucion == reserva.IdLocalizacionRecogida
            ? locRec
            : await _integraciones.ObtenerLocalizacionAsync(reserva.IdLocalizacionDevolucion, cancellationToken);
        var cliente = await _integraciones.ObtenerClienteAsync(reserva.IdCliente, cancellationToken);

        var enlacesConductores = await _reservaConductores.ListarAsync(reserva.IdReserva, cancellationToken);
        var conductoresResp = new List<BookingConductorConsultaDto>();
        foreach (var rc in enlacesConductores.Where(x => !x.EsEliminado))
        {
            var cond = await _integraciones.ObtenerConductorAsync(rc.IdConductor, cancellationToken);
            if (cond is null) continue;
            conductoresResp.Add(new BookingConductorConsultaDto
            {
                Nombres = UnirNombres(cond.Nombre1, cond.Nombre2),
                Apellidos = UnirNombres(cond.Apellido1, cond.Apellido2),
                TipoIdentificacion = cond.TipoIdentificacion,
                NumeroIdentificacion = cond.NumeroIdentificacion,
                EdadConductor = cond.EdadConductor,
                EsPrincipal = rc.EsPrincipal
            });
        }

        var extrasLines = await _reservaExtras.ListarAsync(reserva.IdReserva, cancellationToken);
        var extrasResp = new List<BookingExtraDetalleDto>();
        decimal subtotalExtras = 0;
        foreach (var rx in extrasLines.Where(x => !x.EsEliminado))
        {
            var extra = await _integraciones.ObtenerExtraAsync(rx.IdExtra, cancellationToken);
            extrasResp.Add(new BookingExtraDetalleDto
            {
                IdExtra = rx.IdExtra,
                Nombre = extra?.Nombre ?? $"Extra {rx.IdExtra}",
                Cantidad = rx.Cantidad,
                ValorUnitario = rx.ValorUnitarioExtra,
                Subtotal = rx.SubtotalExtra
            });
            subtotalExtras += rx.SubtotalExtra;
        }

        var subtotalVehiculo = Math.Max(0, reserva.SubtotalReserva - subtotalExtras);
        var codigo = reserva.CodigoReserva;
        var basePath = BookingV2Routes.ReservasBasePath;

        return new BookingConsultaReservaDataDto
        {
            CodigoReserva = codigo,
            EstadoReserva = reserva.EstadoReserva,
            OrigenCanalReserva = reserva.OrigenCanalReserva,
            FechaReservaUtc = FormatearFechaIsoZ(reserva.FechaReservaUtc),
            FechaConfirmacionUtc = reserva.FechaConfirmacionUtc is null ? null : FormatearFechaIsoZ(reserva.FechaConfirmacionUtc.Value),
            FechaCancelacionUtc = reserva.FechaCancelacionUtc is null ? null : FormatearFechaIsoZ(reserva.FechaCancelacionUtc.Value),
            MotivoCancelacion = reserva.MotivoCancelacion,
            Observaciones = reserva.ObservacionesReserva,
            Vehiculo = new BookingVehiculoResumenDto
            {
                IdVehiculo = reserva.IdVehiculo,
                CodigoInterno = vehiculo?.CodigoInterno ?? string.Empty,
                Marca = vehiculo?.Marca ?? string.Empty,
                Modelo = vehiculo?.Modelo ?? string.Empty
            },
            LocalizacionRecogida = new BookingLocalizacionResumenDto
            {
                IdLocalizacion = reserva.IdLocalizacionRecogida,
                Nombre = locRec?.Nombre ?? string.Empty
            },
            LocalizacionDevolucion = new BookingLocalizacionResumenDto
            {
                IdLocalizacion = reserva.IdLocalizacionDevolucion,
                Nombre = locDev?.Nombre ?? string.Empty
            },
            FechaInicio = reserva.FechaRecogida.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            FechaFin = reserva.FechaDevolucion.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            HoraInicio = reserva.HoraRecogida.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            HoraFin = reserva.HoraDevolucion.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            CantidadDias = reserva.CantidadDiasReserva,
            Cliente = cliente is null
                ? new BookingPersonaResponseDto()
                : new BookingPersonaResponseDto
                {
                    Nombres = cliente.Nombres,
                    Apellidos = cliente.Apellidos ?? string.Empty,
                    TipoIdentificacion = cliente.TipoIdentificacion,
                    NumeroIdentificacion = cliente.NumeroIdentificacion,
                    Correo = cliente.Correo,
                    Telefono = cliente.Telefono
                },
            Conductores = conductoresResp,
            Extras = extrasResp,
            SubtotalVehiculo = subtotalVehiculo,
            SubtotalExtras = subtotalExtras,
            Subtotal = reserva.SubtotalReserva,
            Iva = reserva.ValorIva,
            Total = reserva.TotalReserva,
            Links = new BookingReservaConsultaLinksDto
            {
                Self = new BookingHrefDto { Href = $"{basePath}/{codigo}" },
                Factura = new BookingHrefDto { Href = $"{basePath}/{codigo}/factura" },
                Cancelar = new BookingHrefDto { Href = $"{basePath}/{codigo}/cancelar" }
            }
        };
    }

    private async Task<decimal> CalcularSubtotalExtrasAsync(
        List<BookingExtraLineaRequestDto>? extras,
        CancellationToken cancellationToken)
    {
        if (extras is null or { Count: 0 })
            return 0;

        return await CalcularSubtotalExtrasConfirmarAsync(
            extras.Select(e => new BookingConfirmarExtraDto { IdExtra = e.IdExtra, Cantidad = e.Cantidad }).ToList(),
            cancellationToken);
    }

    private async Task<decimal> CalcularSubtotalExtrasConfirmarAsync(
        IReadOnlyList<BookingConfirmarExtraDto> extras,
        CancellationToken cancellationToken)
    {
        if (extras.Count == 0)
            return 0;

        decimal total = 0;
        foreach (var linea in extras)
        {
            if (linea.Cantidad < 1)
                throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "cantidad de extra debe ser al menos 1." });

            var extra = await _integraciones.ObtenerExtraAsync(linea.IdExtra, cancellationToken)
                ?? throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { $"Extra {linea.IdExtra} no encontrado." });

            total += Math.Round(extra.ValorFijo * linea.Cantidad, 2, MidpointRounding.AwayFromZero);
        }

        return total;
    }

    private static void ValidarConfirmarRequest(BookingConfirmarReservaDto request)
    {
        var errors = new List<string>();
        if (request.IdCliente <= 0) errors.Add("idCliente es requerido.");
        if (request.IdVehiculo <= 0) errors.Add("idVehiculo es requerido.");
        if (request.IdLocalizacionRecogida <= 0) errors.Add("idLocalizacionRecogida es requerido.");
        if (request.IdLocalizacionDevolucion <= 0) errors.Add("idLocalizacionDevolucion es requerido.");
        if (string.IsNullOrWhiteSpace(request.FechaRecogida)) errors.Add("fechaRecogida es requerida.");
        if (string.IsNullOrWhiteSpace(request.FechaDevolucion)) errors.Add("fechaDevolucion es requerida.");
        if (string.IsNullOrWhiteSpace(request.HoraRecogida)) errors.Add("horaRecogida es requerida.");
        if (string.IsNullOrWhiteSpace(request.HoraDevolucion)) errors.Add("horaDevolucion es requerida.");
        if (request.Conductores.Count == 0) errors.Add("conductores es requerido.");
        if (request.Conductores.Count(c => c.EsPrincipal) != 1)
            errors.Add("Debe existir exactamente un conductor con esPrincipal=true.");

        if (errors.Count > 0)
            throw new ValidationException("Datos del body inv?lidos o faltantes", errors);
    }

    private static void ValidarCrearRequest(BookingCrearReservaRequestDto request)
    {
        var errors = new List<string>();
        if (request.IdVehiculo <= 0) errors.Add("idVehiculo es requerido.");
        if (request.IdLocalizacionRecogida <= 0) errors.Add("idLocalizacionRecogida es requerido.");
        if (request.IdLocalizacionDevolucion <= 0) errors.Add("idLocalizacionDevolucion es requerido.");
        if (string.IsNullOrWhiteSpace(request.FechaInicio)) errors.Add("fechaInicio es requerida.");
        if (string.IsNullOrWhiteSpace(request.FechaFin)) errors.Add("fechaFin es requerida.");
        if (string.IsNullOrWhiteSpace(request.HoraInicio)) errors.Add("horaInicio es requerida.");
        if (string.IsNullOrWhiteSpace(request.HoraFin)) errors.Add("horaFin es requerida.");
        if (request.Cliente is null) errors.Add("cliente es requerido.");
        if (request.Conductores is null or { Count: 0 }) errors.Add("conductores es requerido.");
        if (request.Conductores?.Count(c => c.EsPrincipal) != 1) errors.Add("Debe existir exactamente un conductor con esPrincipal=true.");

        if (errors.Count > 0)
            throw new ValidationException("Datos del body inv?lidos o faltantes", errors);
    }

    private static DateTime CombinarFechaHora(string fecha, string hora)
    {
        if (!DateOnly.TryParse(fecha, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "fechaInicio/fechaFin inv?lida." });

        if (!TimeOnly.TryParse(hora, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            throw new ValidationException("Datos del body inv?lidos o faltantes", new[] { "horaInicio/horaFin inv?lida." });

        return d.ToDateTime(t, DateTimeKind.Utc);
    }

    private static bool TryParseFechaIso(string? raw, out DateTime fecha)
    {
        fecha = default;
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        return DateTime.TryParse(
            raw,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
            out fecha);
    }

    private static string FormatearFechaIsoZ(DateTime fechaUtc) =>
        fechaUtc.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    private static string UnirNombres(string a, string? b) =>
        string.IsNullOrWhiteSpace(b) ? a.Trim() : $"{a.Trim()} {b.Trim()}".Trim();
}
