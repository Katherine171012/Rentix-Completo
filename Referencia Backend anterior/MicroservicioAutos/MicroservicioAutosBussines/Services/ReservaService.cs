using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Reserva;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Helpers;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Models.Settings;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Models;
using Microsoft.Extensions.Options;

namespace MicroservicioAutosBusiness.Services
{
    public class ReservaService : IReservaService
    {
        private readonly IReservaDataService _reservaDataService;
        private readonly IClienteDataService _clienteDataService;
        private readonly IVehiculoDataService _vehiculoDataService;
        private readonly ILocalizacionDataService _localizacionDataService;
        private readonly IReservaConductorDataService _reservaConductorDataService;
        private readonly IReservaExtraDataService _reservaExtraDataService;
        private readonly IConductorDataService _conductorDataService;
        private readonly CommerceReservaSettings _commerce;

        public ReservaService(
            IReservaDataService reservaDataService,
            IClienteDataService clienteDataService,
            IVehiculoDataService vehiculoDataService,
            ILocalizacionDataService localizacionDataService,
            IReservaConductorDataService reservaConductorDataService,
            IReservaExtraDataService reservaExtraDataService,
            IConductorDataService conductorDataService,
            IOptions<CommerceReservaSettings> commerceOptions)
        {
            _reservaDataService = reservaDataService;
            _clienteDataService = clienteDataService;
            _vehiculoDataService = vehiculoDataService;
            _localizacionDataService = localizacionDataService;
            _reservaConductorDataService = reservaConductorDataService;
            _reservaExtraDataService = reservaExtraDataService;
            _conductorDataService = conductorDataService;
            _commerce = commerceOptions.Value ?? new CommerceReservaSettings();
        }

        public async Task<IEnumerable<VehiculoDisponibleCommerceItemResponse>> BuscarVehiculosDisponiblesAsync(
            BuscarVehiculosDisponiblesRequest request,
            CancellationToken cancellationToken = default)
        {
            if (request.IdLocalizacion <= 0)
                throw new ValidationException("Localización inválida.", new[] { "IdLocalizacion es obligatorio." });
            if (request.FechaFinUtc <= request.FechaInicioUtc)
                throw new ValidationException("Rango de fechas inválido.", new[] { "FechaFinUtc debe ser mayor que FechaInicioUtc." });

            var loc = await _localizacionDataService.ObtenerPorIdAsync(request.IdLocalizacion, cancellationToken);
            if (loc == null) throw new NotFoundException("Localización no encontrada.");
            if (loc.EsEliminado || !string.Equals(loc.EstadoLocalizacion, CatalogoEstados.Activo, StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("La localización no está activa.", Array.Empty<string>());

            var vehiculos = await _vehiculoDataService.BuscarDisponiblesAsync(
                request.IdLocalizacion,
                request.FechaInicioUtc,
                request.FechaFinUtc,
                request.IdCategoriaVehiculo,
                cancellationToken);

            var tz = loc.ZonaHoraria;
            var resultado = new List<VehiculoDisponibleCommerceItemResponse>();
            foreach (var v in vehiculos)
            {
                var dias = ReservaPrecioHelper.CalcularDiasAlquilerInclusiveUtc(request.FechaInicioUtc, request.FechaFinUtc, tz);
                var precio = v.PrecioBaseDia;
                resultado.Add(new VehiculoDisponibleCommerceItemResponse
                {
                    Vehiculo = v.ToResponse(),
                    DiasAlquiler = dias,
                    ZonaHorariaLocalizacion = tz,
                    PrecioPorDiaCongelado = precio,
                    SubtotalEstimadoVehiculo = dias * precio
                });
            }

            return resultado;
        }

        public async Task<ReservaResponse> CrearReservaAsync(CrearReservaRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ReservaValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear reserva", errors);
            ValidarFechasReservaNoHistoricas(request.ResFechaInicio, request.ResFechaFin);

            var cliente = await _clienteDataService.ObtenerPorIdAsync(request.ResIdCliente, cancellationToken)
                ?? throw new NotFoundException("Cliente no encontrado.");
            if (!ClienteEstados.EsActivo(cliente.CliEstado) || cliente.CliEsEliminado)
                throw new ValidationException("El cliente debe estar activo.", Array.Empty<string>());

            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(request.ResIdVehiculo, cancellationToken)
                ?? throw new NotFoundException("Vehículo no encontrado.");
            if (vehiculo.EsEliminado || !VehiculoEstados.EsEstadoDisponibleParaBusqueda(vehiculo.EstadoVehiculo))
                throw new ValidationException("El vehículo no está disponible para reserva.", Array.Empty<string>());

            var loc = await _localizacionDataService.ObtenerPorIdAsync(vehiculo.LocalizacionActual, cancellationToken);
            var tz = loc?.ZonaHoraria;

            var disponible = await _vehiculoDataService.VerificarDisponibilidadAsync(
                request.ResIdVehiculo, request.ResFechaInicio, request.ResFechaFin, null, cancellationToken);
            if (!disponible) throw new ConflictException("El vehículo no está disponible para las fechas seleccionadas (solape PEN/CON).");

            var precioCongelado = request.ResPrecioPorDia.HasValue && request.ResPrecioPorDia.Value > 0
                ? request.ResPrecioPorDia.Value
                : vehiculo.PrecioBaseDia;
            if (precioCongelado <= 0)
                throw new ValidationException("Precio inválido.", new[] { "El vehículo no tiene precio base configurado." });

            var dias = ReservaPrecioHelper.CalcularDiasAlquilerInclusiveUtc(
                request.ResFechaInicio, request.ResFechaFin, tz);
            var subtotal = dias * precioCongelado;

            var model = request.ToDataModel();
            model.ResGuid = Guid.NewGuid();
            model.ResPrecioPorDia = precioCongelado;
            model.ResSubtotal = subtotal;
            model.ResTotalExtra = 0;
            model.ResTotal = subtotal;
            model.ResEstado = ReservaEstados.Pendiente;
            model.ResEsEliminado = false;
            model.ResFechaRegistroUtc = DateTime.UtcNow;
            model.ResCreadoPorUsuario = request.ResCreadoPorUsuario!.Trim();

            var result = await _reservaDataService.CrearAsync(model, cancellationToken);
            var response = result.ToResponse();
            if (string.Equals(response.ResEstado, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase) &&
                ExpiracionPendienteEstaActiva())
            {
                response.ResExpiracionPendienteUtc =
                    NormalizarFechaComoUtc(result.ResFechaRegistroUtc).AddMinutes(_commerce.MinutosExpiracionPendiente);
            }
            return response;
        }

        public async Task<OperationResult> ActualizarReservaAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ReservaValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar reserva", errors);
            ValidarFechasReservaNoHistoricas(request.ResFechaInicio, request.ResFechaFin);

            var reserva = await _reservaDataService.ObtenerPorIdAsync(request.IdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException($"Reserva con ID {request.IdReserva} no encontrada.");
            if (ReservaYaVencio(reserva.ResFechaFin))
                throw new ValidationException("No se puede modificar una reserva vencida.", Array.Empty<string>());

            if (string.Equals(reserva.ResEstado, ReservaEstados.Cancelada, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(reserva.ResEstado, ReservaEstados.Finalizada, StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException(
                    "No se puede modificar una reserva cancelada/finalizada.",
                    Array.Empty<string>());
            }

            if (ReservaEstados.EsReservaConfirmada(reserva.ResEstado))
            {
                throw new ValidationException(
                    "No se puede modificar una reserva confirmada.",
                    Array.Empty<string>());
            }

            await _reservaDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Reserva actualizada exitosamente.");
        }

        public async Task<ReservaResponse?> ObtenerPorIdAsync(
            int idReserva,
            string? usuario,
            bool esAdministrador,
            CancellationToken cancellationToken = default)
        {
            var result = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (result == null) throw new NotFoundException($"Reserva con ID {idReserva} no encontrada.");
            if (!esAdministrador && !await EsClientePropietarioReservaAsync(usuario ?? string.Empty, result, cancellationToken))
                throw new NotFoundException($"Reserva con ID {idReserva} no encontrada.");
            var r = result.ToResponse();
            AplicarExpiracionPendiente(r, result);

            // No usar Task.WhenAll aquí: todos los servicios comparten el mismo DbContext scoped.
            // Ejecutar en secuencia evita "A second operation was started on this context instance...".
            var cliente = await _clienteDataService.ObtenerPorIdAsync(result.ResIdCliente, cancellationToken);
            if (cliente != null)
            {
                r.Cliente = new ReservaClienteDetalleResponse
                {
                    IdCliente = cliente.IdCliente,
                    NombreCompleto = ConstruirNombreCliente(cliente),
                    TipoIdentificacion = cliente.CliTipoIdentificacion,
                    NumeroIdentificacion = cliente.CliNumeroIdentificacion,
                    CorreoElectronico = cliente.CliCorreoElectronico,
                    Telefono = cliente.CliTelefono
                };
            }

            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(result.ResIdVehiculo, cancellationToken);
            if (vehiculo != null)
            {
                r.Vehiculo = new ReservaVehiculoDetalleResponse
                {
                    IdVehiculo = vehiculo.IdVehiculo,
                    CodigoInternoVehiculo = vehiculo.CodigoInternoVehiculo,
                    PlacaVehiculo = vehiculo.PlacaVehiculo,
                    ModeloVehiculo = ConstruirNombreVehiculo(vehiculo),
                    NombreMarca = vehiculo.NombreMarca,
                    NombreCategoria = vehiculo.NombreCategoria,
                    NombreLocalizacion = vehiculo.NombreLocalizacion,
                    PrecioBaseDia = vehiculo.PrecioBaseDia,
                    EstadoVehiculo = vehiculo.EstadoVehiculo
                };
            }

            var extras = await _reservaExtraDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            r.Extras = extras
                .Select(x => new ReservaExtraDetalleResponse
                {
                    IdReservaXExtra = x.IdReservaXExtra,
                    IdExtra = x.RxeIdExtra,
                    NombreExtra = x.NombreExtra,
                    Cantidad = x.RxeCantidad,
                    PrecioPorDia = x.RxePrecioPorDia,
                    Total = x.RxeTotal
                })
                .ToList();

            var conductores = await _reservaConductorDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            r.Conductores = conductores
                .Where(x =>
                    !x.ConductorEsEliminado &&
                    CatalogoEstados.EsActivo(x.RxcEstado) &&
                    CatalogoEstados.EsActivo(x.EstadoConductor))
                .Select(x => new ReservaConductorDetalleResponse
                {
                    IdConductor = x.RxcIdConductor,
                    CodigoConductor = x.CodigoConductor ?? string.Empty,
                    NombreCompleto = x.NombreConductor ?? string.Empty,
                    NumeroLicencia = x.NumeroLicencia ?? string.Empty,
                    FechaVencimientoLicencia = x.FechaVencimientoLicencia ?? default,
                    RxcEsPrincipal = x.RxcEsPrincipal
                })
                .ToList();

            return r;
        }

        public async Task<IEnumerable<ReservaResponse>> ListarReservasAsync(
            string? usuarioFiltroVendedor,
            bool esAdministrador,
            CancellationToken cancellationToken = default)
        {
            var results = await _reservaDataService.ListarAsync(cancellationToken);
            if (!esAdministrador && !string.IsNullOrWhiteSpace(usuarioFiltroVendedor))
            {
                var u = usuarioFiltroVendedor.Trim();
                results = results.Where(r =>
                    r.ResCreadoPorUsuario != null &&
                    r.ResCreadoPorUsuario.Equals(u, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var respuestas = results.Select(x =>
            {
                var r = x.ToResponse();
                AplicarExpiracionPendiente(r, x);
                return r;
            }).ToList();

            foreach (var reserva in respuestas)
            {
                await EnriquecerClienteEnReservaAsync(reserva, cancellationToken);
                await EnriquecerVehiculoEnReservaAsync(reserva, cancellationToken);
            }

            return respuestas;
        }

        public async Task<BusinessPagedResult<ReservaResponse>> BuscarReservasAsync(ReservaFiltroRequest filtro, CancellationToken cancellationToken = default)
        {
            var pagedResult = await _reservaDataService.BuscarPaginadoAsync(filtro.ToDataModel(), cancellationToken);

            var items = pagedResult.Items.Select(x =>
            {
                var r = x.ToResponse();
                AplicarExpiracionPendiente(r, x);
                return r;
            }).ToList();

            foreach (var reserva in items)
            {
                await EnriquecerClienteEnReservaAsync(reserva, cancellationToken);
                await EnriquecerVehiculoEnReservaAsync(reserva, cancellationToken);
            }

            return new BusinessPagedResult<ReservaResponse>
            {
                Items = items,
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalRecords = pagedResult.TotalRecords
            };
        }

        public async Task<ConfirmarReservaOutcome> ConfirmarReservaAsync(
            int idReserva,
            string usuario,
            bool esAdministrador,
            bool esVendedor,
            CancellationToken cancellationToken = default)
        {
            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return ConfirmarReservaOutcome.Fail("Reserva no encontrada.");

            var puedeConfirmar = esAdministrador || esVendedor;
            if (!puedeConfirmar)
                puedeConfirmar = await EsClientePropietarioReservaAsync(usuario, reserva, cancellationToken);
            if (!puedeConfirmar)
                return ConfirmarReservaOutcome.Fail("No tiene permisos para confirmar esta reserva.");

            if (ReservaYaVencio(reserva.ResFechaFin))
                return ConfirmarReservaOutcome.Fail("No se puede confirmar una reserva vencida.");

            if (reserva.ResEsEliminado)
                return ConfirmarReservaOutcome.Fail("No se puede confirmar una reserva eliminada.");

            if (string.Equals(reserva.ResEstado, ReservaEstados.Cancelada, StringComparison.OrdinalIgnoreCase))
                return ConfirmarReservaOutcome.Fail("No se puede confirmar una reserva cancelada.");

            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
                return ConfirmarReservaOutcome.Fail($"No se puede confirmar una reserva en estado {reserva.ResEstado}.");

            if (ExpiracionPendienteEstaActiva())
            {
                var expira = NormalizarFechaComoUtc(reserva.ResFechaRegistroUtc)
                    .AddMinutes(_commerce.MinutosExpiracionPendiente);
                if (DateTime.UtcNow > expira)
                    return ConfirmarReservaOutcome.Fail("La reserva pendiente ha expirado.");
            }

            var cliente = await _clienteDataService.ObtenerPorIdAsync(reserva.ResIdCliente, cancellationToken);
            if (cliente == null) return ConfirmarReservaOutcome.Fail("Cliente no encontrado.");
            if (!ClienteEstados.EsActivo(cliente.CliEstado) || cliente.CliEsEliminado)
                return ConfirmarReservaOutcome.Fail("El cliente debe estar activo para confirmar.");

            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(reserva.ResIdVehiculo, cancellationToken);
            if (vehiculo == null) return ConfirmarReservaOutcome.Fail("Vehículo no encontrado.");
            if (vehiculo.EsEliminado || !VehiculoEstados.EsOperativoParaRestriccionCatalogo(vehiculo.EstadoVehiculo))
                return ConfirmarReservaOutcome.Fail("El vehículo no está operativo.");

            var disponible = await _vehiculoDataService.VerificarDisponibilidadAsync(
                reserva.ResIdVehiculo, reserva.ResFechaInicio, reserva.ResFechaFin, idReserva, cancellationToken);
            if (!disponible)
                return ConfirmarReservaOutcome.Fail("El vehículo ya no está disponible en el rango de la reserva.");

            var principal = await _reservaConductorDataService.ObtenerConductorPrincipalAsync(idReserva, cancellationToken);
            if (principal == null)
                return ConfirmarReservaOutcome.Fail("Debe asignarse un conductor principal antes de confirmar.");

            var conductor = await _conductorDataService.ObtenerPorIdAsync(principal.RxcIdConductor, cancellationToken);
            if (conductor == null) return ConfirmarReservaOutcome.Fail("Conductor principal no encontrado.");
            if (conductor.EsEliminado || !CatalogoEstados.EsActivo(conductor.EstadoConductor))
                return ConfirmarReservaOutcome.Fail("El conductor principal debe estar activo.");
            var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
            if (conductor.FechaVencimientoLicencia < hoy)
                return ConfirmarReservaOutcome.Fail("La licencia del conductor principal está vencida.");

            try
            {
                var impuestoPorcentaje = _commerce.ImpuestoPorcentaje > 0 ? _commerce.ImpuestoPorcentaje : 15m;
                var fac = await _reservaDataService.ConfirmarReservaEmitirFacturaAsync(
                    idReserva,
                    usuario,
                    impuestoPorcentaje,
                    cancellationToken);
                return ConfirmarReservaOutcome.Ok(fac.IdFactura, fac.FacNumero, "Reserva confirmada y factura emitida.");
            }
            catch (InvalidOperationException ex)
            {
                return ConfirmarReservaOutcome.Fail(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return ConfirmarReservaOutcome.Fail(ex.Message);
            }
        }

        public async Task<OperationResult> CancelarReservaAsync(
            int idReserva,
            string usuario,
            bool esAdministrador,
            bool esVendedor,
            CancellationToken cancellationToken = default)
        {
            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return OperationResult.Fail("Reserva no encontrada.");
            if (ReservaYaVencio(reserva.ResFechaFin))
                return OperationResult.Fail("No se puede cancelar una reserva vencida.");

            if (!EstadoPermiteCancelacion(reserva.ResEstado))
                return OperationResult.Fail($"No se puede cancelar una reserva en estado {reserva.ResEstado}.");

            var puedeCancelar = esAdministrador || esVendedor;
            if (!puedeCancelar)
                puedeCancelar = await EsClientePropietarioReservaAsync(usuario, reserva, cancellationToken);
            if (!puedeCancelar)
                return OperationResult.Fail("No tiene permisos para cancelar esta reserva.");

            await _reservaDataService.CambiarEstadoAsync(idReserva, ReservaEstados.Cancelada, usuario, cancellationToken);
            return OperationResult.Ok("Reserva cancelada correctamente.");
        }

        public async Task<OperationResult> ReprogramarReservaAsync(int idReserva, ReprogramarReservaRequest request, string usuario, CancellationToken cancellationToken = default)
        {
            var errors = ReservaValidator.ValidarReprogramacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al reprogramar reserva", errors);
            ValidarFechasReservaNoHistoricas(request.ResFechaInicio, request.ResFechaFin);

            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return OperationResult.Fail("Reserva no encontrada.");
            if (ReservaYaVencio(reserva.ResFechaFin))
                return OperationResult.Fail("No se puede reprogramar una reserva vencida.");

            if (reserva.ResEstado == ReservaEstados.Cancelada ||
                reserva.ResEstado == ReservaEstados.Inactiva ||
                reserva.ResEstado == ReservaEstados.Finalizada)
            {
                return OperationResult.Fail($"No se puede reprogramar una reserva en estado {reserva.ResEstado}.");
            }

            var disponible = await _vehiculoDataService.VerificarDisponibilidadAsync(
                reserva.ResIdVehiculo,
                request.ResFechaInicio,
                request.ResFechaFin,
                idReserva,
                cancellationToken);
            if (!disponible)
                return OperationResult.Fail("No se puede reprogramar: existe cruce con otra reserva activa del vehículo.");

            var updateRequest = new ActualizarReservaRequest
            {
                IdReserva = idReserva,
                ResFechaInicio = request.ResFechaInicio,
                ResFechaFin = request.ResFechaFin,
                ResPrecioPorDia = reserva.ResPrecioPorDia,
                ResEstado = reserva.ResEstado,
                ResObservacion = request.ResObservacion ?? reserva.ResObservacion,
                ResModificadoPorUsuario = string.IsNullOrWhiteSpace(request.ResModificadoPorUsuario) ? usuario : request.ResModificadoPorUsuario,
                ResModificadoDesde = "API_REPROGRAMAR"
            };

            var veh = await _vehiculoDataService.ObtenerPorIdAsync(reserva.ResIdVehiculo, cancellationToken);
            var loc = veh != null ? await _localizacionDataService.ObtenerPorIdAsync(veh.LocalizacionActual, cancellationToken) : null;
            var dias = ReservaPrecioHelper.CalcularDiasAlquilerInclusiveUtc(
                request.ResFechaInicio, request.ResFechaFin, loc?.ZonaHoraria);
            var nuevoSubtotal = dias * reserva.ResPrecioPorDia;

            var dm = updateRequest.ToDataModel();
            dm.ResSubtotal = nuevoSubtotal;
            dm.ResTotalExtra = reserva.ResTotalExtra;
            dm.ResTotal = nuevoSubtotal + reserva.ResTotalExtra;
            dm.ResFechaModificacionUtc = DateTime.UtcNow;
            dm.ResAccionUltima = "REPROGRAMAR";

            await _reservaDataService.ActualizarAsync(dm, cancellationToken);
            return OperationResult.Ok("Reserva reprogramada exitosamente.");
        }

        public async Task<OperationResult> IniciarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return OperationResult.Fail("Reserva no encontrada.");
            if (ReservaYaVencio(reserva.ResFechaFin))
                return OperationResult.Fail("No se puede iniciar una reserva vencida.");

            if (reserva.ResEstado == ReservaEstados.Cancelada || reserva.ResEstado == ReservaEstados.Inactiva)
                return OperationResult.Fail($"No se puede iniciar una reserva en estado {reserva.ResEstado}.");

            if (!ReservaEstados.EsReservaConfirmada(reserva.ResEstado))
                return OperationResult.Fail("Solo se puede iniciar una reserva confirmada.");

            await _reservaDataService.CambiarEstadoAsync(idReserva, ReservaEstados.EnCurso, usuario, cancellationToken);
            return OperationResult.Ok("Reserva iniciada exitosamente.");
        }

        public async Task<OperationResult> FinalizarReservaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
        {
            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return OperationResult.Fail("Reserva no encontrada.");
            if (ReservaYaVencio(reserva.ResFechaFin))
                return OperationResult.Fail("No se puede finalizar una reserva vencida.");

            if (reserva.ResEstado != ReservaEstados.EnCurso)
                return OperationResult.Fail("No se puede finalizar una reserva que no haya sido iniciada.");

            await _reservaDataService.CambiarEstadoAsync(idReserva, ReservaEstados.Finalizada, usuario, cancellationToken);
            return OperationResult.Ok("Reserva finalizada exitosamente.");
        }

        private void AplicarExpiracionPendiente(ReservaResponse response, ReservaDataModel model)
        {
            if (string.Equals(model.ResEstado, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase) &&
                ExpiracionPendienteEstaActiva())
            {
                response.ResExpiracionPendienteUtc =
                    NormalizarFechaComoUtc(model.ResFechaRegistroUtc).AddMinutes(_commerce.MinutosExpiracionPendiente);
            }
            else
                response.ResExpiracionPendienteUtc = null;
        }

        private bool ExpiracionPendienteEstaActiva() => _commerce.MinutosExpiracionPendiente > 0;

        private static DateTime NormalizarFechaComoUtc(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc)
                return value;

            return DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }

        private static void ValidarFechasReservaNoHistoricas(DateTime fechaInicioUtc, DateTime fechaFinUtc)
        {
            var ahoraUtc = DateTime.UtcNow;
            var errores = new List<string>();

            if (fechaInicioUtc < ahoraUtc)
                errores.Add("La fecha de inicio debe ser mayor o igual a la fecha actual UTC.");

            if (fechaFinUtc <= fechaInicioUtc)
                errores.Add("La fecha de fin debe ser mayor a la fecha de inicio.");

            if (errores.Count > 0)
                throw new ValidationException("Fechas de reserva inválidas.", errores);
        }

        private static bool ReservaYaVencio(DateTime resFechaFinUtc) => DateTime.UtcNow > resFechaFinUtc;

        private async Task<bool> EsClientePropietarioReservaAsync(
            string usuario,
            ReservaDataModel reserva,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(usuario))
                return false;

            var usuarioNormalizado = usuario.Trim();

            if (!string.IsNullOrWhiteSpace(reserva.ResCreadoPorUsuario) &&
                string.Equals(reserva.ResCreadoPorUsuario.Trim(), usuarioNormalizado, StringComparison.OrdinalIgnoreCase))
                return true;

            var cliente = await _clienteDataService.ObtenerPorIdAsync(reserva.ResIdCliente, cancellationToken);
            if (cliente == null)
                return false;

            return !string.IsNullOrWhiteSpace(cliente.CliCorreoElectronico) &&
                   string.Equals(cliente.CliCorreoElectronico.Trim(), usuarioNormalizado, StringComparison.OrdinalIgnoreCase);
        }

        private async Task EnriquecerClienteEnReservaAsync(ReservaResponse reserva, CancellationToken cancellationToken)
        {
            var cliente = await _clienteDataService.ObtenerPorIdAsync(reserva.ResIdCliente, cancellationToken);
            if (cliente == null)
                return;

            reserva.Cliente = new ReservaClienteDetalleResponse
            {
                IdCliente = cliente.IdCliente,
                NombreCompleto = ConstruirNombreCliente(cliente),
                TipoIdentificacion = cliente.CliTipoIdentificacion,
                NumeroIdentificacion = cliente.CliNumeroIdentificacion,
                CorreoElectronico = cliente.CliCorreoElectronico,
                Telefono = cliente.CliTelefono
            };
        }

        private async Task EnriquecerVehiculoEnReservaAsync(ReservaResponse reserva, CancellationToken cancellationToken)
        {
            var vehiculo = await _vehiculoDataService.ObtenerPorIdAsync(reserva.ResIdVehiculo, cancellationToken);
            if (vehiculo == null)
                return;

            reserva.Vehiculo = new ReservaVehiculoDetalleResponse
            {
                IdVehiculo = vehiculo.IdVehiculo,
                CodigoInternoVehiculo = vehiculo.CodigoInternoVehiculo,
                PlacaVehiculo = vehiculo.PlacaVehiculo,
                ModeloVehiculo = ConstruirNombreVehiculo(vehiculo),
                NombreMarca = vehiculo.NombreMarca,
                NombreCategoria = vehiculo.NombreCategoria,
                NombreLocalizacion = vehiculo.NombreLocalizacion,
                PrecioBaseDia = vehiculo.PrecioBaseDia,
                EstadoVehiculo = vehiculo.EstadoVehiculo
            };
        }

        private static string ConstruirNombreCliente(ClienteDataModel cliente)
        {
            var nombreCompleto = $"{cliente.CliNombres} {cliente.CliApellidos}".Trim();
            if (!string.IsNullOrWhiteSpace(nombreCompleto))
                return nombreCompleto;

            if (!string.IsNullOrWhiteSpace(cliente.CliRazonSocial))
                return cliente.CliRazonSocial.Trim();

            return $"Cliente #{cliente.IdCliente}";
        }

        private static string ConstruirNombreVehiculo(VehiculoDataModel vehiculo)
        {
            if (!string.IsNullOrWhiteSpace(vehiculo.ModeloVehiculo))
                return vehiculo.ModeloVehiculo.Trim();

            if (!string.IsNullOrWhiteSpace(vehiculo.PlacaVehiculo))
                return vehiculo.PlacaVehiculo.Trim();

            return $"Vehículo #{vehiculo.IdVehiculo}";
        }

        private static bool EstadoPermiteCancelacion(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
                return false;

            return string.Equals(estado, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase)
                   || ReservaEstados.EsReservaConfirmada(estado)
                   || string.Equals(estado, "PPA", StringComparison.OrdinalIgnoreCase)
                   || string.Equals(estado, "PARCIALMENTEPAGADA", StringComparison.OrdinalIgnoreCase);
        }
    }
}
