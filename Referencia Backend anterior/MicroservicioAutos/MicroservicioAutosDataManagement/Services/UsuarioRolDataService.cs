using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class UsuarioRolDataService : IUsuarioRolDataService
    {
        private readonly IUnitOfWork _uow;

        public UsuarioRolDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<UsuarioRolDataModel?> ObtenerPorIdAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.UsuariosRoles.ObtenerPorIdAsync(idUsuarioRol);
            return entity is null ? null : UsuarioRolDataMapper.ToDataModel(entity);
        }

        public async Task<List<UsuarioRolDataModel>> ListarPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.UsuariosRoles.ListarPorUsuarioAsync(idUsuario);
            return entities.Select(UsuarioRolDataMapper.ToDataModel).ToList();
        }

        public async Task<List<UsuarioRolDataModel>> ListarPorRolAsync(int idRol, CancellationToken cancellationToken = default)
        {
            var entities = await _uow.UsuariosRoles.ListarPorRolAsync(idRol);
            return entities.Select(UsuarioRolDataMapper.ToDataModel).ToList();
        }

        public async Task<UsuarioRolDataModel> CrearAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = UsuarioRolDataMapper.ToEntity(model);
            await _uow.UsuariosRoles.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return UsuarioRolDataMapper.ToDataModel(entity);
        }

        public async Task EliminarAsync(int idUsuarioRol, CancellationToken cancellationToken = default)
        {
            await _uow.UsuariosRoles.EliminarAsync(idUsuarioRol);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
            string nombreRolNormalizado,
            int? excluirIdUsuarioRol,
            int? excluirIdUsuario,
            CancellationToken cancellationToken = default) =>
            _uow.UsuariosRoles.ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
                nombreRolNormalizado,
                excluirIdUsuarioRol,
                excluirIdUsuario);

        public Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(
            int idUsuario,
            string nombreRolNormalizado,
            CancellationToken cancellationToken = default) =>
            _uow.UsuariosRoles.UsuarioTieneAsignacionActivaPorNombreRolAsync(idUsuario, nombreRolNormalizado);
    }
}
