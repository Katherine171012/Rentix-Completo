using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.UsuarioRol;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IUsuarioRolService
    {
        Task<OperationResult> AsignarRolAsync(AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> QuitarRolAsync(int idUsuarioRol, CancellationToken cancellationToken = default);
        Task<IEnumerable<UsuarioRolResponse>> ListarRolesPorUsuarioAsync(int idUsuario, CancellationToken cancellationToken = default);
    }
}
