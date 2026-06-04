using MicroservicioAutosDataManagement.Common;
using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class AuditoriaDataService : IAuditoriaDataService
    {
        private readonly IUnitOfWork _uow;

        public AuditoriaDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<AuditoriaDataModel?> ObtenerPorIdAsync(long idAuditoria, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Auditorias.ObtenerPorIdAsync(idAuditoria);
            return entity is null ? null : AuditoriaDataMapper.ToDataModel(entity);
        }

        public async Task<List<AuditoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Auditorias.ListarAsync();
            return entities.Select(AuditoriaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<AuditoriaDataModel>> ListarPorTablaAsync(string tablaAfectada, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Auditorias.ListarPorTablaAsync(tablaAfectada);
            return entities.Select(AuditoriaDataMapper.ToDataModel).ToList();
        }

        public async Task<List<AuditoriaDataModel>> ListarPorUsuarioAsync(string usuarioEjecutor, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Auditorias.ListarPorUsuarioAsync(usuarioEjecutor);
            return entities.Select(AuditoriaDataMapper.ToDataModel).ToList();
        }

        public async Task<DataPagedResult<AuditoriaDataModel>> BuscarPaginadoAsync(AuditoriaFiltroDataModel filtro, CancellationToken cancellationToken = default)
        {
            var todos = await _uow.Auditorias.ListarAsync();
            var query = todos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro.TablaAfectada))
                query = query.Where(a => a.TablaAfectada == filtro.TablaAfectada);

            if (!string.IsNullOrWhiteSpace(filtro.Operacion))
                query = query.Where(a => a.Operacion == filtro.Operacion);

            if (!string.IsNullOrWhiteSpace(filtro.UsuarioEjecutor))
                query = query.Where(a => a.UsuarioEjecutor == filtro.UsuarioEjecutor);

            var total = query.Count();
            var items = query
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

        public async Task RegistrarAsync(AuditoriaDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = AuditoriaDataMapper.ToEntity(model);
            await _uow.Auditorias.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
