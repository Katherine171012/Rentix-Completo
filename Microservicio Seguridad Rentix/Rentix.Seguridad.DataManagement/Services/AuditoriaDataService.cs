using Rentix.Seguridad.DataManagement.Common;
using Rentix.Seguridad.DataManagement.Interfaces;
using Rentix.Seguridad.DataManagement.Mappers;
using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Services;

public class AuditoriaDataService : IAuditoriaDataService
{
    private readonly IUnitOfWork _uow;

    public AuditoriaDataService(IUnitOfWork uow) => _uow = uow;

    public async Task<AuditoriaDataModel?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default)
    {
        var e = await _uow.Auditorias.ObtenerPorIdAsync(idAuditoria, cancellationToken);
        return e is null ? null : AuditoriaDataMapper.ToDataModel(e);
    }

    public async Task<List<AuditoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var list = await _uow.Auditorias.ListarAsync(cancellationToken);
        return list.Select(AuditoriaDataMapper.ToDataModel).ToList();
    }

    public async Task<DataPagedResult<AuditoriaDataModel>> BuscarPaginadoAsync(
        AuditoriaFiltroDataModel filtro,
        CancellationToken cancellationToken = default)
    {
        var todos = await _uow.Auditorias.ListarAsync(cancellationToken);
        var query = todos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtro.TablaAfectada))
            query = query.Where(a => a.TablaAfectada == filtro.TablaAfectada);

        if (!string.IsNullOrWhiteSpace(filtro.Operacion))
            query = query.Where(a => a.Operacion == filtro.Operacion);

        if (!string.IsNullOrWhiteSpace(filtro.UsuarioEjecutor))
            query = query.Where(a => a.UsuarioEjecutor == filtro.UsuarioEjecutor);

        var total = query.Count();
        var items = query
            .OrderByDescending(a => a.FechaEventoUtc)
            .Skip((filtro.PageNumber - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .Select(AuditoriaDataMapper.ToDataModel)
            .ToList();

        return new DataPagedResult<AuditoriaDataModel>
        {
            Items = items,
            PageNumber = filtro.PageNumber,
            PageSize = filtro.PageSize,
            TotalRecords = total
        };
    }
}
