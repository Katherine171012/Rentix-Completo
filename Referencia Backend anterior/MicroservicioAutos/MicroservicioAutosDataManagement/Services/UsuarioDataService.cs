using MicroservicioAutosDataManagement.Interfaces;
using MicroservicioAutosDataManagement.Mappers;
using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Services
{
    public class UsuarioDataService : IUsuarioDataService
    {
        private readonly IUnitOfWork _uow;

        public UsuarioDataService(IUnitOfWork uow) => _uow = uow;

        public async Task<UsuarioDataModel?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerPorIdAsync(idUsuario);
            return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task<UsuarioDataModel?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerPorUsernameAsync(username);
            return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task<UsuarioDataModel?> ObtenerPorUsernameIgnoreCaseAsync(string username, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerPorUsernameIgnoreCaseAsync(username);
            return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task<UsuarioDataModel?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerPorCorreoAsync(correo);
            return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task<UsuarioDataModel?> ObtenerPorCorreoIgnoreCaseAsync(string correo, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerPorCorreoIgnoreCaseAsync(correo);
            return entity is null ? null : UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task<List<UsuarioDataModel>> ListarAsync(CancellationToken cancellationToken = default)
        {
            var entities = await _uow.Usuarios.ListarAsync();
            return entities.Select(UsuarioDataMapper.ToDataModel).ToList();
        }

        public async Task<UsuarioDataModel> CrearAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = UsuarioDataMapper.ToEntity(model);
            await _uow.Usuarios.InsertarAsync(entity);
            await _uow.SaveChangesAsync(cancellationToken);
            return UsuarioDataMapper.ToDataModel(entity);
        }

        public async Task ActualizarAsync(UsuarioDataModel model, CancellationToken cancellationToken = default)
        {
            var entity = await _uow.Usuarios.ObtenerParaActualizarAsync(model.IdUsuario)
                ?? throw new KeyNotFoundException($"Usuario {model.IdUsuario} no encontrado.");

            // Username y credenciales no se modifican aquí (cambio de clave vía ActualizarPasswordAsync).
            entity.Correo = model.Correo;
            entity.EstadoUsuario = model.EstadoUsuario;
            entity.Activo = model.Activo;
            entity.ModificadoPorUsuario = model.ModificadoPorUsuario;
            entity.FechaModificacionUtc = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task EliminarLogicoAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            await _uow.Usuarios.EliminarAsync(idUsuario);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task ReactivarAsync(int idUsuario, CancellationToken cancellationToken = default)
        {
            await _uow.Usuarios.ReactivarAsync(idUsuario);
            await _uow.SaveChangesAsync(cancellationToken);
        }

        public async Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario, CancellationToken cancellationToken = default)
        {
            await _uow.Usuarios.ActualizarPasswordAsync(idUsuario, passwordHash, passwordSalt, modificadoPorUsuario);
            await _uow.SaveChangesAsync(cancellationToken);
        }
    }
}
