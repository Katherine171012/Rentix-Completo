using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Usuario;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IUsuarioService
    {
        Task<UsuarioResponse> CrearUsuarioAsync(CrearUsuarioRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> ActualizarUsuarioAsync(ActualizarUsuarioRequest request, CancellationToken cancellationToken = default);
        Task<UsuarioResponse?> ObtenerPorIdAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task<IEnumerable<UsuarioResponse>> ListarUsuariosAsync(CancellationToken cancellationToken = default);
        Task<BusinessPagedResult<UsuarioResponse>> BuscarUsuariosAsync(UsuarioFiltroRequest filtro, CancellationToken cancellationToken = default);
        Task<OperationResult> InactivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task<OperationResult> ActivarUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
        Task<OperationResult> CambiarClaveAsync(int idUsuario, CambiarClaveUsuarioRequest request, CancellationToken cancellationToken = default);
    }
}
