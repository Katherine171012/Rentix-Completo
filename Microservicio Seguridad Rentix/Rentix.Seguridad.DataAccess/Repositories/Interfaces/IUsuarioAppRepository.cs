using Rentix.Seguridad.DataAccess.Entities;

namespace Rentix.Seguridad.DataAccess.Repositories.Interfaces;

public interface IUsuarioAppRepository
{
    Task<UsuarioAppEntity?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<UsuarioAppEntity?> ObtenerPorUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<UsuarioAppEntity?> ObtenerPorUsernameIgnoreCaseAsync(string username, CancellationToken cancellationToken = default);
    Task<UsuarioAppEntity?> ObtenerPorCorreoIgnoreCaseAsync(string correo, CancellationToken cancellationToken = default);
    Task<UsuarioAppEntity?> ObtenerPorIdClienteAsync(int idCliente, CancellationToken cancellationToken = default);
    Task<List<UsuarioAppEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task<UsuarioAppEntity?> ObtenerParaActualizarAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task InsertarAsync(UsuarioAppEntity usuario, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task ReactivarAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task ActualizarPasswordAsync(int idUsuario, string passwordHash, string passwordSalt, string? modificadoPorUsuario, CancellationToken cancellationToken = default);
}
