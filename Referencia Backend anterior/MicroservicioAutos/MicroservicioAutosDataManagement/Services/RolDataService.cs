using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class RolDataService : IRolDataService
    {
        private readonly IUnitOfWork _uow;

        public RolDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<RolDataModel?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Roles.ObtenerPorIdAsync(idRol);
            return entity is null ? null : RolDataMapper.ToDataModel(entity);
        }

        public async Task<RolDataModel?> ObtenerPorNombreAsync(string nombreRol, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Roles.ObtenerPorNombreAsync(nombreRol);
            return entity is null ? null : RolDataMapper.ToDataModel(entity);
        }

        public async Task<List<RolDataModel>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Roles.ListarAsync();
            return entities.Select(RolDataMapper.ToDataModel).ToList();
        }

        public async Task<RolDataModel> CrearAsync(RolDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = RolDataMapper.ToEntity(model);
            await _uow.Roles.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return RolDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(RolDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = RolDataMapper.ToEntity(model);
            await _uow.Roles.ActualizarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idRol, CancellationToken cancellationToken = default)
        {
            await _uow.Roles.EliminarLogicoAsync(idRol);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
