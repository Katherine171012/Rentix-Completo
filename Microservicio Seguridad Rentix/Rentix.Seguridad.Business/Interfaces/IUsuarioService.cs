using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Usuario;

namespace Rentix.Seguridad.Business.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioResponse> CrearUsuarioAsync(CrearUsuarioRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarUsuarioAsync(ActualizarUsuarioRequest request, CancellationToken cancellationToken = default);
    Task<UsuarioResponse?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<IEnumerable<UsuarioResponse>> ListarUsuariosAsync(CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<OperationResult> ActivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    Task<OperationResult> CambiarClaveAsync(int idUsuario, CambiarClaveUsuarioRequest request, CancellationToken cancellationToken = default);
}
