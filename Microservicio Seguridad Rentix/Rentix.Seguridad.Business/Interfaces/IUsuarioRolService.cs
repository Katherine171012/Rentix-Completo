using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.UsuarioRol;

namespace Rentix.Seguridad.Business.Interfaces;

public interface IUsuarioRolService
{
    Task<OperationResult> AsignarRolAsync(AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> QuitarRolAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
    Task<IEnumerable<UsuarioRolResponse>> ListarRolesPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
}
