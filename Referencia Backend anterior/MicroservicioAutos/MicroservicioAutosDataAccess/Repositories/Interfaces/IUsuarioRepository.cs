using MicroservicioAutosDataAccess.Entities;

namespace MicroservicioAutosDataAccess.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<UsuarioAppEntity?> ObtenerPorIdAsync(int idUsuario);
        Task<UsuarioAppEntity?> ObtenerPorUsernameAsync(string username);
        Task<UsuarioAppEntity?> ObtenerPorUsernameIgnoreCaseAsync(string username);
        Task<UsuarioAppEntity?> ObtenerPorCorreoAsync(string correo);
        Task<UsuarioAppEntity?> ObtenerPorCorreoIgnoreCaseAsync(string correo);
        Task<UsuarioAppEntity?> ObtenerPorIdClienteAsync(int idCliente);
        Task<UsuarioAppEntity?> ObtenerParaActualizarAsync(int idUsuario);
        Task<List<UsuarioAppEntity>> ListarAsync();
        Task InsertarAsync(UsuarioAppEntity usuario);
        Task EliminarAsync(int idUsuario);
        Task ReactivarAsync(int idUsuario);
        Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario);
        Task<int> GuardarCambiosAsync();
    }
}
