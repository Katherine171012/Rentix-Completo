using Rentix.Reservas.Business.Common;
using Rentix.Reservas.Business.DTOs;
using Rentix.Reservas.Business.Exceptions;
using Rentix.Reservas.Business.Interfaces;
using Rentix.Reservas.Business.Mappers;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.Business.Services;

public class ReservaExtraService : IReservaExtraService
{
    private readonly IReservaExtraDataService _extras;
    private readonly IReservaDataService _reservas;

    public ReservaExtraService(IReservaExtraDataService extras, IReservaDataService reservas)
    {
        _extras = extras;
        _reservas = reservas;
    }

    public async Task<OperationResult> AgregarExtraAsync(AgregarReservaExtraRequest request, CancellationToken cancellationToken = default)
    {
        var reserva = await _reservas.ObtenerPorIdAsync(request.RxeIdReserva, cancellationToken)
            ?? throw new NotFoundException("Reserva no encontrada.");
        if (!string.Equals(reserva.EstadoReserva, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Solo se pueden agregar extras en reservas pendientes (PEN).", Array.Empty<string>());

        if (await _extras.ExisteReservaExtraAsync(request.RxeIdReserva, request.RxeIdExtra, null, cancellationToken))
            throw new ConflictException("El extra ya está asociado a la reserva.");

        var subtotal = Math.Round(request.RxeCantidad * request.RxePrecioPorDia, 2, MidpointRounding.AwayFromZero);
        var model = new ReservaExtraDataModel
        {
            IdReserva = request.RxeIdReserva,
            IdExtra = request.RxeIdExtra,
            Cantidad = request.RxeCantidad,
            ValorUnitarioExtra = request.RxePrecioPorDia,
            SubtotalExtra = subtotal,
            OrigenRegistro = "AGREGAR_V1"
        };
        await _extras.CrearAsync(model, cancellationToken);
        return OperationResult.Ok("Extra agregado a la reserva.");
    }

    public async Task<OperationResult> QuitarExtraAsync(int idReservaXExtra, CancellationToken cancellationToken = default)
    {
        var ex = await _extras.ObtenerPorIdAsync(idReservaXExtra, cancellationToken)
            ?? throw new NotFoundException("Extra de reserva no encontrado.");
        var reserva = await _reservas.ObtenerPorIdAsync(ex.IdReserva, cancellationToken)
            ?? throw new NotFoundException("Reserva no encontrada.");
        if (!string.Equals(reserva.EstadoReserva, ReservaEstados.Pendiente, StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("Solo se pueden quitar extras en reservas pendientes (PEN).", Array.Empty<string>());
        await _extras.InactivarAsync(idReservaXExtra, null, cancellationToken);
        return OperationResult.Ok("Extra quitado de la reserva.");
    }

    public async Task<IEnumerable<ReservaExtraResponse>> ListarExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _extras.ListarAsync(idReserva, cancellationToken);
        return list.Select(ReservaExtraMapper.ToResponse).ToList();
    }
}
