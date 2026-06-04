using Rentix.Seguridad.DataAccess.Entities;

namespace Rentix.Seguridad.DataAccess.Repositories.Interfaces;

public interface IUsuarioRolRepository
{
    Task<UsuarioRolEntity?> ObtenerPorIdAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
    Task<List<UsuarioRolEntity>> ListarPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task InsertarAsync(UsuarioRolEntity usuarioRol, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
    Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
        string nombreRolNormalizado,
        int? excluirIdUsuarioRol,
        int? excluirIdUsuario,
        CancellationToken cancellationToken = default);
    Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado, CancellationToken cancellationToken = default);
}
