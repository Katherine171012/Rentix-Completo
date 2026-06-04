using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Mappers;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Services;

public class ReservaConductorService : IReservaConductorService
{
    private readonly IReservaConductorDataService _conductores;
    private readonly IReservaDataService _reservas;

    public ReservaConductorService(IReservaConductorDataService conductores, IReservaDataService reservas)
    {
        _conductores = conductores;
        _reservas = reservas;
    }

    public async Task<OperationResult> AsignarConductorAsync(AsignarReservaConductorRequest request, CancellationToken cancellationToken = default)
    {
        var reserva = await _reservas.ObtenerPorIdAsync(request.RxcIdReserva, cancellationToken)
            ?? throw new NotFoundException("Reserva no encontrada.");
        if (!string.Equals(reserva.EstadoReserva, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Solo se pueden asignar conductores en reservas pendientes (PEN).", Array.Empty<string>());
        if (DateTime.UtcNow > reserva.FechaFin)
            throw new ValidationException("No se pueden modificar conductores de una reserva vencida.", Array.Empty<string>());

        if (await _conductores.ExisteReservaConductorAsync(request.RxcIdReserva, request.RxcIdConductor, null, cancellationToken))
            throw new ConflictException("El conductor ya está asignado a la reserva.");

        if (request.RxcEsPrincipal)
        {
            var principal = await _conductores.ObtenerPrincipalActivoPorReservaAsync(request.RxcIdReserva, cancellationToken);
            if (principal is not null)
                throw new ConflictException(
                    "La reserva ya tiene un conductor principal. Quite o cambie el principal actual antes de asignar otro.");
        }

        var model = new ReservaConductorDataModel
        {
            IdReserva = request.RxcIdReserva,
            IdConductor = request.RxcIdConductor,
            TipoConductor = request.RxcEsPrincipal ? ReservaConductorTipos.Principal : ReservaConductorTipos.Adicional,
            EsPrincipal = request.RxcEsPrincipal,
            OrigenRegistro = "ASIGNAR_V1"
        };
        await _conductores.CrearAsync(model, cancellationToken);
        return OperationResult.Ok("Conductor asignado a la reserva.");
    }

    public async Task<OperationResult> QuitarConductorAsync(int idReservaXConductor, CancellationToken cancellationToken = default)
    {
        var rc = await _conductores.ObtenerPorIdAsync(idReservaXConductor, cancellationToken)
            ?? throw new NotFoundException("Asignación no encontrada.");
        var reserva = await _reservas.ObtenerPorIdAsync(rc.IdReserva, cancellationToken)
            ?? throw new NotFoundException("Reserva no encontrada.");
        if (!string.Equals(reserva.EstadoReserva, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Solo se pueden quitar conductores en reservas pendientes (PEN).", Array.Empty<string>());
        await _conductores.InactivarAsync(idReservaXConductor, null, cancellationToken);
        return OperationResult.Ok("Conductor quitado de la reserva.");
    }

    public async Task<IEnumerable<ReservaConductorResponse>> ListarConductoresPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _conductores.ListarAsync(idReserva, cancellationToken);
        return list.Select(ReservaConductorMapper.ToResponse).ToList();
    }
}
