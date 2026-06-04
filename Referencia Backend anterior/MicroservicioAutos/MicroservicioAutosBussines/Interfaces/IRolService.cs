using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Rol;

namespace MicroservicioAutosBusiness.Interfaces
{
    public interface IRolService
    {
        Task<RolResponse> CrearRolAsync(CrearRolRequest request, CancellationToken cancellationToken = default);
        Task<OperationResult> ActualizarRolAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default);
        Task<RolResponse?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default);
        Task<IEnumerable<RolResponse>> ListarRolesAsync(CancellationToken cancellationToken = default);
        Task<OperationResult> InactivarRolAsync(int idRol, CancellationToken cancellationToken = default);
    }
}
