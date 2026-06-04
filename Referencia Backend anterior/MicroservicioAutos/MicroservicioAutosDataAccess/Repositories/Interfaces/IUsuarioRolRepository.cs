using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IUsuarioRolRepository
    {
        Task<UsuarioRolEntity?> ObtenerPorIdAsync(int idUsuarioRol);
        Task<List<UsuarioRolEntity>> ListarPorUsuarioAsync(int idUsuario);
        Task<List<UsuarioRolEntity>> ListarPorRolAsync(int idRol);
        Task InsertarAsync(UsuarioRolEntity usuarioRol);
        Task EliminarAsync(int idUsuarioRol);

        /// <summary>
        /// Usuarios distintos (cuenta activa y sin eliminar) con asignación activa al rol cuyo nombre coincide en mayúsculas.
        /// </summary>
        Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
            string nombreRolNormalizado,
            int? excluirIdUsuarioRol,
            int? excluirIdUsuario);

        Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado);

        Task<int> GuardarCambiosAsync();
    }
}
