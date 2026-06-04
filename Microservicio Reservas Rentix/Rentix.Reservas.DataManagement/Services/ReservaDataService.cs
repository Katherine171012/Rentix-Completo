using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataAccess.Helpers;
using Rentix.Reservas.DataManagement.Common;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Mappers;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Services;

public class ReservaDataService : IReservaDataService
{
    private readonly IUnitOfWork _uow;

    public ReservaDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<ReservaDataModel?> ObtenerPorIdAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Reservas.ObtenerPorIdAsync(idReserva, cancellationToken);
        return e is null ? null : ReservaDataMapper.ToDataModel(e);
    }

    public async Task<ReservaDataModel?> ObtenerPorCodigoAsync(string codigoReserva, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Reservas.ObtenerPorCodigoAsync(codigoReserva, cancellationToken);
        return e is null ? null : ReservaDataMapper.ToDataModel(e);
    }

    public async Task<bool> VerificarDisponibilidadVehiculoAsync(
        int idVehiculo,
        DateTime fechaInicio,
        DateTime fechaFin,
        int? excluirIdReserva,
        CancellationToken cancellationToken = default)
    {
        var solapa = await _uow.Reservas.ExisteSolapeVehiculoAsync(
            idVehiculo, fechaInicio, fechaFin, excluirIdReserva, cancellationToken);
        return !solapa;
    }

    public async Task<string> GenerarCodigoReservaBookingAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var prefijo = $"RC-{year}-";
        for (var intento = 0; intento < 50; intento++)
        {
            var secuencia = await _uow.Reservas.ContarCodigosConPrefijoAsync(prefijo, cancellationToken) + 1 + intento;
            var codigo = $"{prefijo}{secuencia:D5}";
            if (!await _uow.Reservas.ExisteCodigoReservaAsync(codigo, null, cancellationToken))
                return codigo;
        }

        return $"{prefijo}{Guid.NewGuid():N}"[..Math.Min(40, prefijo.Length + 12)];
    }

    public async Task<List<ReservaDataModel>> ListarAsync(bool soloActivas, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Reservas.ListarAsync(soloActivas, cancellationToken);
        return list.Select(ReservaDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<ReservaDataModel>> BuscarPaginadoAsync(
        int? idCliente,
        int? idVehiculo,
        string? estado,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _uow.Reservas.BuscarPaginadoAsync(
            idCliente, idVehiculo, estado, fechaDesde, fechaHasta, creadoPorUsuario, pageNumber, pageSize, cancellationToken);
        return new DataPagedResult<ReservaDataModel>
        {
            Items = items.Select(ReservaDataMapper.ToDataModel).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = (int)Math.Min(total, int.MaxValue)
        };
    }

    public Task<bool> ExisteCodigoReservaAsync(string codigoReserva, int? excludeIdReserva, CancellationToken cancellationToken = default) =>
        _uow.Reservas.ExisteCodigoReservaAsync(codigoReserva, excludeIdReserva, cancellationToken);

    public async Task<bool> ExistePorIdAsync(int idReserva, CancellationToken cancellationToken = default) =>
        await _uow.Reservas.ObtenerPorIdAsync(idReserva, cancellationToken) is not null;

    public async Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
    {
        model.GuidReserva = model.GuidReserva == default ? Guid.NewGuid() : model.GuidReserva;
        var entity = ReservaDataMapper.ToEntity(model);
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.FechaReservaUtc = entity.FechaReservaUtc == default ? DateTime.UtcNow : entity.FechaReservaUtc;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? "API" : model.ServicioOrigen.Trim();
        if (string.IsNullOrWhiteSpace(entity.EstadoReserva))
            entity.EstadoReserva = ReservaEstados.Pendiente;
        await _uow.Reservas.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return ReservaDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(model.IdReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {model.IdReserva} no encontrada.");
        entity.CodigoReserva = model.CodigoReserva.Trim();
        entity.IdCliente = model.IdCliente;
        entity.IdVehiculo = model.IdVehiculo;
        entity.IdLocalizacionRecogida = model.IdLocalizacionRecogida;
        entity.IdLocalizacionDevolucion = model.IdLocalizacionDevolucion;
        entity.FechaRecogida = model.FechaRecogida;
        entity.HoraRecogida = model.HoraRecogida;
        entity.FechaDevolucion = model.FechaDevolucion;
        entity.HoraDevolucion = model.HoraDevolucion;
        entity.FechaHoraRecogida = model.FechaHoraRecogida;
        entity.FechaHoraDevolucion = model.FechaHoraDevolucion;
        entity.EdadConductorPrincipal = model.EdadConductorPrincipal;
        entity.CantidadDiasReserva = model.CantidadDiasReserva;
        entity.SubtotalReserva = model.SubtotalReserva;
        entity.ValorIva = model.ValorIva;
        entity.TotalReserva = model.TotalReserva;
        entity.ObservacionesReserva = string.IsNullOrWhiteSpace(model.ObservacionesReserva) ? null : model.ObservacionesReserva.Trim();
        entity.OrigenCanalReserva = model.OrigenCanalReserva.Trim();
        entity.EstadoReserva = string.IsNullOrWhiteSpace(model.EstadoReserva) ? entity.EstadoReserva : model.EstadoReserva.Trim();
        entity.FechaConfirmacionUtc = model.FechaConfirmacionUtc;
        entity.FechaCancelacionUtc = model.FechaCancelacionUtc;
        entity.MotivoCancelacion = string.IsNullOrWhiteSpace(model.MotivoCancelacion) ? null : model.MotivoCancelacion.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? entity.ServicioOrigen : model.ServicioOrigen.Trim();
        entity.ModificacionIp = string.IsNullOrWhiteSpace(model.ModificacionIp) ? null : model.ModificacionIp.Trim();
        entity.FechaInicio = model.FechaInicio;
        entity.FechaFin = model.FechaFin;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idReserva, string? motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        entity.EsEliminado = true;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task MarcarConfirmadaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        entity.EstadoReserva = ReservaEstados.Confirmada;
        entity.FechaConfirmacionUtc = DateTime.UtcNow;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task MarcarCanceladaAsync(int idReserva, string usuario, string? motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        entity.EstadoReserva = ReservaEstados.Cancelada;
        entity.FechaCancelacionUtc = DateTime.UtcNow;
        entity.MotivoCancelacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task MarcarEmitidaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        entity.EstadoReserva = ReservaEstados.Emitida;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task MarcarFinalizadaAsync(int idReserva, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        entity.EstadoReserva = ReservaEstados.Finalizada;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task ReprogramarFechasAsync(int idReserva, DateTime fechaInicio, DateTime fechaFin, string? observacion, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Reservas.ObtenerParaActualizarAsync(idReserva, cancellationToken)
            ?? throw new KeyNotFoundException($"Reserva {idReserva} no encontrada.");
        var inicioUtc = DateTimeUtcHelper.EnsureUtc(fechaInicio);
        var finUtc = DateTimeUtcHelper.EnsureUtc(fechaFin);
        entity.FechaInicio = inicioUtc;
        entity.FechaFin = finUtc;
        entity.FechaHoraRecogida = inicioUtc;
        entity.FechaHoraDevolucion = finUtc;
        entity.FechaRecogida = DateOnly.FromDateTime(inicioUtc);
        entity.FechaDevolucion = DateOnly.FromDateTime(finUtc);
        entity.HoraRecogida = TimeOnly.FromDateTime(inicioUtc);
        entity.HoraDevolucion = TimeOnly.FromDateTime(finUtc);
        var dias = Math.Max(1, (int)Math.Ceiling((fechaFin - fechaInicio).TotalDays));
        entity.CantidadDiasReserva = dias;
        if (!string.IsNullOrWhiteSpace(observacion))
            entity.ObservacionesReserva = observacion.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
