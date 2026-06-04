using System.Linq;
using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Mappers;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Services;

public class ReservaExtraDataService : IReservaExtraDataService
{
    private readonly IUnitOfWork _uow;

    public ReservaExtraDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<ReservaExtraDataModel?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var e = await _uow.ReservasExtras.ObtenerPorIdAsync(id, cancellationToken);
        return e is null ? null : ReservaExtraDataMapper.ToDataModel(e);
    }

    public async Task<List<ReservaExtraDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _uow.ReservasExtras.ListarAsync(idReserva, cancellationToken);
        return list.Select(ReservaExtraDataMapper.ToDataModel).ToList();
    }

    public Task<bool> ExisteReservaExtraAsync(int idReserva, int idExtra, int? excludeId, CancellationToken cancellationToken = default) =>
        _uow.ReservasExtras.ExisteReservaExtraAsync(idReserva, idExtra, excludeId, cancellationToken);

    public async Task<ReservaExtraDataModel> CrearAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default)
    {
        model.ReservaExtraGuid = model.ReservaExtraGuid == default ? Guid.NewGuid() : model.ReservaExtraGuid;
        var entity = ReservaExtraDataMapper.ToEntity(model);
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? "API" : model.OrigenRegistro.Trim();
        if (string.IsNullOrWhiteSpace(entity.EstadoReservaExtra))
            entity.EstadoReservaExtra = ReservaExtraEstados.Activo;
        await _uow.ReservasExtras.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return ReservaExtraDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ReservaExtraDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.ReservasExtras.ObtenerParaActualizarAsync(model.IdReservaExtra, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva extra {model.IdReservaExtra} no encontrado.");
        entity.IdReserva = model.IdReserva;
        entity.IdExtra = model.IdExtra;
        entity.Cantidad = model.Cantidad;
        entity.ValorUnitarioExtra = model.ValorUnitarioExtra;
        entity.SubtotalExtra = model.SubtotalExtra;
        entity.EstadoReservaExtra = string.IsNullOrWhiteSpace(model.EstadoReservaExtra) ? entity.EstadoReservaExtra : model.EstadoReservaExtra.Trim();
        entity.OrigenRegistro = string.IsNullOrWhiteSpace(model.OrigenRegistro) ? entity.OrigenRegistro : model.OrigenRegistro.Trim();
        entity.ModificadoDesdeIp = string.IsNullOrWhiteSpace(model.ModificadoDesdeIp) ? null : model.ModificadoDesdeIp.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int id, string? motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.ReservasExtras.ObtenerParaActualizarAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva extra {id} no encontrado.");
        entity.EsEliminado = true;
        entity.EstadoReservaExtra = ReservaExtraEstados.Inactivo;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> SumarSubtotalExtrasPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _uow.ReservasExtras.ListarAsync(idReserva, cancellationToken);
        return list.Sum(x => x.SubtotalExtra);
    }
}
