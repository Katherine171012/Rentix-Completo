using Rentix.Seguridad.DataManagement.Models;

namespace Rentix.Seguridad.DataManagement.Interfaces;

public interface IUsuarioRolDataService
{
    Task<UsuarioRolDataModel?> ObtenerPorIdAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
    Task<List<UsuarioRolDataModel>> ListarPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task CrearAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default);
    Task EliminarAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
    Task<int> ContarUsuariosActivosConAsignacionActivaPorNombreRolAsync(
        string nombreRolNormalizado,
        int? excluirIdUsuarioRol,
        int? excluirIdUsuario,
        CancellationToken cancellationToken = default);
    Task<bool> UsuarioTieneAsignacionActivaPorNombreRolAsync(int idUsuario, string nombreRolNormalizado, CancellationToken cancellationToken = default);
}
