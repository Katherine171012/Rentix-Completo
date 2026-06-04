using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.ReservaConductor;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataAccess.Constants;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class ReservaConductorService : IReservaConductorService
    {
        private readonly IReservaConductorDataService _reservaConductorDataService;
        private readonly IReservaDataService _reservaDataService;
        private readonly IConductorDataService _conductorDataService;

        public ReservaConductorService(
            IReservaConductorDataService reservaConductorDataService,
            IReservaDataService reservaDataService,
            IConductorDataService conductorDataService)
        {
            _reservaConductorDataService = reservaConductorDataService;
            _reservaDataService = reservaDataService;
            _conductorDataService = conductorDataService;
        }

        public async Task<OperationResult> AsignarConductorAsync(AsignarReservaConductorRequest request, CancellationToken cancellationToken = default)
        {
            var errors = ReservaConductorValidator.ValidarAsignacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al asignar conductor", errors);

            var reserva = await _reservaDataService.ObtenerPorIdAsync(request.RxcIdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException("Reserva no encontrada.");
            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, System.StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Solo se pueden asignar conductores en reservas pendientes (PEN).", Array.Empty<string>());
            if (ReservaYaVencio(reserva.ResFechaFin))
                throw new ValidationException("No se pueden modificar conductores de una reserva vencida.", Array.Empty<string>());

            var conductor = await _conductorDataService.ObtenerPorIdAsync(request.RxcIdConductor, cancellationToken);
            if (conductor == null) throw new NotFoundException("Conductor no encontrado.");
            if (conductor.EsEliminado || !CatalogoEstados.EsActivo(conductor.EstadoConductor))
                throw new ValidationException("El conductor debe estar activo.", Array.Empty<string>());

            var actuales = await _reservaConductorDataService.ListarPorReservaAsync(request.RxcIdReserva, cancellationToken);
            if (actuales.Any(x => x.RxcIdConductor == request.RxcIdConductor))
                throw new ConflictException("El conductor ya está asignado a la reserva.");

            if (request.RxcEsPrincipal)
            {
                var principalActual = await _reservaConductorDataService.ObtenerConductorPrincipalAsync(request.RxcIdReserva, cancellationToken);
                if (principalActual != null)
                {
                    throw new ConflictException(
                        "La reserva ya tiene un conductor principal. Quite o cambie el principal actual antes de asignar otro.");
                }
            }

            await _reservaConductorDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Conductor asignado a la reserva.");
        }

        public async Task<OperationResult> QuitarConductorAsync(int idReservaXConductor, CancellationToken cancellationToken = default)
        {
            var errors = ReservaConductorValidator.ValidarEliminacion(idReservaXConductor);
            if (errors.Count > 0) throw new ValidationException("ID de relación inválido", errors);

            var rc = await _reservaConductorDataService.ObtenerPorIdAsync(idReservaXConductor, cancellationToken);
            if (rc == null) throw new NotFoundException("Asignación no encontrada.");

            var reserva = await _reservaDataService.ObtenerPorIdAsync(rc.RxcIdReserva, cancellationToken);
            if (reserva == null) throw new NotFoundException("Reserva no encontrada.");
            if (!string.Equals(reserva.ResEstado, ReservaEstados.Pendiente, System.StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Solo se pueden quitar conductores en reservas pendientes (PEN).", Array.Empty<string>());
            if (ReservaYaVencio(reserva.ResFechaFin))
                throw new ValidationException("No se pueden modificar conductores de una reserva vencida.", Array.Empty<string>());

            await _reservaConductorDataService.EliminarAsync(idReservaXConductor, cancellationToken);
            return OperationResult.Ok("Conductor removido de la reserva.");
        }

        public async Task<IEnumerable<ReservaConductorResponse>> ListarConductoresPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
        {
            var results = await _reservaConductorDataService.ListarPorReservaAsync(idReserva, cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        private static bool ReservaYaVencio(DateTime resFechaFinUtc) => DateTime.UtcNow > resFechaFinUtc;
    }
}
