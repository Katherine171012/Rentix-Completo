using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaExtra;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Helpers;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class ReservaExtraService : IReservaExtraService
    {
        private readonly IReservaExtraDataService _reservaExtraDataService;
        private readonly IReservaDataService _reservaDataService;
        private readonly IExtraDataService _extraDataService;
        private readonly IVehiculoDataService _vehiculoDataService;
        private readonly ILocalizacionDataService _localizacionDataService;

        public ReservaExtraService(
            IReservaExtraDataService reservaExtraDataService,
            IReservaDataService reservaDataService,
            IExtraDataService extraDataService,
            IVehiculoDataService vehiculoDataService,
            ILocalizacionDataService localizacionDataService)
        {
            _reservaExtraDataService = reservaExtraDataService;
            _reservaDataService = reservaDataService;
            _extraDataService = extraDataService;
            _vehiculoDataService = vehiculoDataService;
            _localizacionDataService = localizacionDataService;
        }

        public async Task<OperationResult> AgregarExtraAsync(AgregarReservaExtraRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ReservaExtraValidator.ValidarAgregacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al agregar extra a reserva", errors);

            var reserva = await _reservaDataService.ObtenerPorIdAsync(request.RxeIdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException("Reserva no encontrada.");
            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, System.StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Solo se pueden agregar extras a reservas pendientes (PEN).", Array.Empty<string>());
            if (ReservaYaVencio(reserva.ResFechaFin))
                throw new ValidationException("No se pueden modificar extras de una reserva vencida.", Array.Empty<string>());

            var extra = await _extraDataService.ObtenerPorIdAsync(request.RxeIdExtra, cancellationToken);
            if (extra == null) throw new NotFoundException("Servicio extra no encontrado.");
            if (extra.EsEliminado || !CatalogoEstados.EsActivo(extra.EstadoExtra))
                throw new ValidationException("El extra no está activo.", Array.Empty<string>());

            var lineas = await _reservaExtraDataService.ListarPorReservaAsync(request.RxeIdReserva, cancellationToken);
            if (lineas.Any(l => l.RxeIdExtra == request.RxeIdExtra))
                throw new ConflictException("Este extra ya está agregado a la reserva.");

            var veh = await _vehiculoDataService.ObtenerPorIdAsync(reserva.ResIdVehiculo, cancellationToken);
            var loc = veh != null ? await _localizacionDataService.ObtenerPorIdAsync(veh.LocalizacionActual, cancellationToken) : null;
            var dias = ReservaPrecioHelper.CalcularDiasAlquilerInclusiveUtc(
                reserva.ResFechaInicio, reserva.ResFechaFin, loc?.ZonaHoraria);

            var precio = extra.ValorFijo;
            if (precio <= 0)
                throw new ValidationException("Precio inválido.", new[] { "El extra no tiene ValorFijo válido en catálogo." });

            var totalLinea = request.RxeCantidad * precio * dias;

            var dm = request.ToDataModel();
            dm.RxePrecioPorDia = precio;
            dm.RxeTotal = totalLinea;

            await _reservaExtraDataService.CrearAsync(dm, cancellationToken);
            await RecalcularTotalesReservaAsync(request.RxeIdReserva, cancellationToken);
            return OperationResult.Ok("Servicio extra agregado a la reserva.");
        }

        public async Task<OperationResult> QuitarExtraAsync(int idReservaXExtra, CancellationToken cancellationToken = default)
        {
            var errors = ReservaExtraValidator.ValidarEliminacion(idReservaXExtra);
            if (errors.Count > 0) throw new ValidationException("ID de relación inválido", errors);

            var linea = await _reservaExtraDataService.ObtenerPorIdAsync(idReservaXExtra, cancellationToken);
            if (linea == null) throw new NotFoundException("Línea de extra no encontrada.");

            var reserva = await _reservaDataService.ObtenerPorIdAsync(linea.RxeIdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException("Reserva no encontrada.");
            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, System.StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Solo se pueden quitar extras en reservas pendientes (PEN).", Array.Empty<string>());
            if (ReservaYaVencio(reserva.ResFechaFin))
                throw new ValidationException("No se pueden modificar extras de una reserva vencida.", Array.Empty<string>());

            await _reservaExtraDataService.EliminarAsync(idReservaXExtra, cancellationToken);
            await RecalcularTotalesReservaAsync(linea.RxeIdReserva, cancellationToken);
            return OperationResult.Ok("Servicio extra removido de la reserva.");
        }

        public async Task<IEnumerable<ReservaExtraResponse>> ListarExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var results = await _reservaExtraDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        private async Task RecalcularTotalesReservaAsync(int idReserva, CancellationToken cancellationToken)
        {
            var reserva = await _reservaDataService.ObtenerPorIdAsync(idReserva, cancellationToken);
            if (reserva == null) return;

            var extras = await _reservaExtraDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            var totalExtra = extras.Sum(e => e.RxeTotal);
            var total = reserva.ResSubtotal + totalExtra;

            await _reservaDataService.ActualizarMontosReservaAsync(
                idReserva,
                reserva.ResSubtotal,
                totalExtra,
                total,
                null,
                cancellationToken);
        }

        private static bool ReservaYaVencio(DateTime resFechaFinUtc) => DateTime.UtcNow > resFechaFinUtc;
    }
}
