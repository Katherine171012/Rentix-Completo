using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Mappers;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Services;

public class ReservaConductorDataService : IReservaConductorDataService
{
    private readonly IUnitOfWork _uow;

    public ReservaConductorDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<ReservaConductorDataModel?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var e = await _uow.ReservasConductores.ObtenerPorIdAsync(id, cancellationToken);
        return e is null ? null : ReservaConductorDataMapper.ToDataModel(e);
    }

    public async Task<List<ReservaConductorDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _uow.ReservasConductores.ListarAsync(idReserva, cancellationToken);
        return list.Select(ReservaConductorDataMapper.ToDataModel).ToList();
    }

    public Task<bool> ExisteReservaConductorAsync(int idReserva, int idConductor, int? excludeId, CancellationToken cancellationToken = default) =>
        _uow.ReservasConductores.ExisteReservaConductorAsync(idReserva, idConductor, excludeId, cancellationToken);

    public async Task<ReservaConductorDataModel> CrearAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default)
    {
        model.ReservaConductorGuid = model.ReservaConductorGuid == default ? Guid.NewGuid() : model.ReservaConductorGuid;
        var entity = ReservaConductorDataMapper.ToEntity(model);
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.FechaAsignacionUtc = entity.FechaAsignacionUtc == default ? DateTime.UtcNow : entity.FechaAsignacionUtc;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        if (string.IsNullOrWhiteSpace(entity.EstadoReservaConductor))
            entity.EstadoReservaConductor = ReservaConductorEstados.Activo;
        await _uow.ReservasConductores.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return ReservaConductorDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ReservaConductorDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.ReservasConductores.ObtenerParaActualizarAsync(model.IdReservaConductor, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva conductor {model.IdReservaConductor} no encontrado.");
        entity.IdReserva = model.IdReserva;
        entity.IdConductor = model.IdConductor;
        entity.TipoConductor = model.TipoConductor.Trim();
        entity.EsPrincipal = model.EsPrincipal;
        entity.EstadoReservaConductor = string.IsNullOrWhiteSpace(model.EstadoReservaConductor) ? entity.EstadoReservaConductor : model.EstadoReservaConductor.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? entity.OrigenRegistro : model.OrigenRegistro.Trim();
        entity.ModificadoDesdeIp = string.IsNullOrWhiteSpace(model.ModificadoDesdeIp) ? null : model.ModificadoDesdeIp.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int id, string? motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.ReservasConductores.ObtenerParaActualizarAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva conductor {id} no encontrado.");
        entity.EsEliminado = true;
        entity.EstadoReservaConductor = ReservaConductorEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task<ReservaConductorDataModel?> ObtenerPrincipalActivoPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var e = await _uow.ReservasConductores.ObtenerPrincipalActivoPorReservaAsync(idReserva, cancellationToken);
        return e is null ? null : ReservaConductorDataMapper.ToDataModel(e);
    }
}
