using MicroservicioAutosDataManagement.Models;

namespace MicroservicioAutosDataManagement.Interfaces
{
    public interface IUsuarioDataService
    {
        Task<UsuarioDataModel?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task<UsuarioDataModel?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default);
        Task<UsuarioDataModel?> ObtenerPorUsernameIgnoreCaseAsync(string username, CancellationToken cancellationToken = default);
        Task<UsuarioDataModel?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default);
        Task<UsuarioDataModel?> ObtenerPorCorreoIgnoreCaseAsync(string correo, CancellationToken cancellationToken = default);
        Task<List<UsuarioDataModel>> ListarAsync(CancellationToken cancellationToken = default);
        Task<UsuarioDataModel> CrearAsync(UsuarioDataModel model, CancellationToken cancellationToken = default);
        Task ActualizarAsync(UsuarioDataModel model, CancellationToken cancellationToken = default);
        Task EliminarLogicoAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task ReactivarAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario, CancellationToken cancellationToken = default);
    }
}
