using Rentix.Reservas.DataAccess.Constants;
using Rentix.Reservas.DataManagement.Common;
using Rentix.Reservas.DataManagement.Interfaces;
using Rentix.Reservas.DataManagement.Mappers;
using Rentix.Reservas.DataManagement.Models;

namespace Rentix.Reservas.DataManagement.Services;

public class FacturaDataService : IFacturaDataService
{
    private readonly IUnitOfWork _uow;

    public FacturaDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<FacturaDataModel?> ObtenerPorIdAsync(int idFactura, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Facturas.ObtenerPorIdAsync(idFactura, cancellationToken);
        return e is null ? null : FacturaDataMapper.ToDataModel(e);
    }

    public async Task<List<FacturaDataModel>> ListarAsync(int? idReserva, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Facturas.ListarAsync(idReserva, cancellationToken);
        return list.Select(FacturaDataMapper.ToDataModel).ToList();
    }

    public async Task<List<FacturaDataModel>> ListarPorClienteAsync(int idCliente, CancellationToken cancellationToken = default)
    {
        var list = await _uow.Facturas.ListarPorClienteAsync(idCliente, cancellationToken);
        return list.Select(FacturaDataMapper.ToDataModel).ToList();
    }

    public async Task<FacturaDataModel?> ObtenerPrimeraPorReservaAsync(int idReserva, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Facturas.ObtenerPrimeraPorReservaAsync(idReserva, cancellationToken);
        return e is null ? null : FacturaDataMapper.ToDataModel(e);
    }

    public async Task<DataPagedResult<FacturaDataModel>> BuscarPaginadoAsync(
        int? idCliente,
        string? numero,
        string? estado,
        int? idReserva,
        DateTime? fechaDesde,
        DateTime? fechaHasta,
        string? creadoPorUsuario,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _uow.Facturas.BuscarPaginadoAsync(
            idCliente, numero, estado, idReserva, fechaDesde, fechaHasta, creadoPorUsuario, pageNumber, pageSize, cancellationToken);
        return new DataPagedResult<FacturaDataModel>
        {
            Items = items.Select(FacturaDataMapper.ToDataModel).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = (int)Math.Min(total, int.MaxValue)
        };
    }

    public Task<bool> ExisteNumeroFacturaAsync(string numeroFactura, int? excludeIdFactura, CancellationToken cancellationToken = default) =>
        _uow.Facturas.ExisteNumeroFacturaAsync(numeroFactura, excludeIdFactura, cancellationToken);

    public async Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
    {
        model.GuidFactura = model.GuidFactura == default ? Guid.NewGuid() : model.GuidFactura;
        var entity = FacturaDataMapper.ToEntity(model);
        entity.EsEliminado = false;
        entity.FechaRegistroUtc = DateTime.UtcNow;
        entity.FechaEmision = entity.FechaEmision == default ? DateTime.UtcNow : entity.FechaEmision;
        entity.RowVersion = 1;
        entity.CreadoPorUsuario = string.IsNullOrWhiteSpace(model.CreadoPorUsuario) ? "SYSTEM" : model.CreadoPorUsuario.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? "API" : model.ServicioOrigen.Trim();
        if (string.IsNullOrWhiteSpace(entity.Estado))
            entity.Estado = FacturaEstados.Abierta;
        if (string.IsNullOrWhiteSpace(entity.NumeroFactura))
            entity.NumeroFactura = "PENDIENTE";
        await _uow.Facturas.InsertarAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return FacturaDataMapper.ToDataModel(entity);
    }

    public async Task ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Facturas.ObtenerParaActualizarAsync(model.IdFactura, cancellationToken)
            ?? throw new KeyNotFoundException($"Factura {model.IdFactura} no encontrada.");
        entity.IdCliente = model.IdCliente;
        entity.IdReserva = model.IdReserva;
        entity.FechaEmision = model.FechaEmision;
        entity.Subtotal = model.Subtotal;
        entity.ValorIva = model.ValorIva;
        entity.Total = model.Total;
        entity.ObservacionesFactura = string.IsNullOrWhiteSpace(model.ObservacionesFactura) ? null : model.ObservacionesFactura.Trim();
        entity.OrigenCanalFactura = string.IsNullOrWhiteSpace(model.OrigenCanalFactura) ? null : model.OrigenCanalFactura.Trim();
        entity.Estado = string.IsNullOrWhiteSpace(model.Estado) ? entity.Estado : model.Estado.Trim();
        entity.NumeroFactura = model.NumeroFactura.Trim();
        entity.ServicioOrigen = string.IsNullOrWhiteSpace(model.ServicioOrigen) ? entity.ServicioOrigen : model.ServicioOrigen.Trim();
        entity.ModificacionIp = string.IsNullOrWhiteSpace(model.ModificacionIp) ? null : model.ModificacionIp.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(model.ModificadoPorUsuario) ? "SYSTEM" : model.ModificadoPorUsuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task InactivarAsync(int idFactura, string? motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Facturas.ObtenerParaActualizarAsync(idFactura, cancellationToken)
            ?? throw new KeyNotFoundException($"Factura {idFactura} no encontrada.");
        entity.EsEliminado = true;
        entity.Estado = FacturaEstados.Inactiva;
        entity.FechaInhabilitacionUtc = DateTime.UtcNow;
        entity.MotivoInhabilitacion = string.IsNullOrWhiteSpace(motivo) ? null : motivo.Trim();
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = "SYSTEM";
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task AnularAsync(int idFactura, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _uow.Facturas.ObtenerParaActualizarAsync(idFactura, cancellationToken)
            ?? throw new KeyNotFoundException($"Factura {idFactura} no encontrada.");
        entity.Estado = FacturaEstados.Inactiva;
        entity.FechaModificacionUtc = DateTime.UtcNow;
        entity.ModificadoPorUsuario = string.IsNullOrWhiteSpace(usuario) ? "SYSTEM" : usuario.Trim();
        entity.RowVersion = checked(entity.RowVersion + 1);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
