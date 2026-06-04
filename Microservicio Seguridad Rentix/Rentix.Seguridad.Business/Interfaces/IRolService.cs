using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Rol;

namespace Rentix.Seguridad.Business.Interfaces;

public interface IRolService
{
    Task<RolResponse> CrearRolAsync(CrearRolRequest request, CancellationToken cancellationToken = default);
    Task<OperationResult> ActualizarRolAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default);
    Task<RolResponse?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default);
    Task<IEnumerable<RolResponse>> ListarRolesAsync(CancellationToken cancellationToken = default);
    Task<OperationResult> InactivarRolAsync(int idRol, CancellationToken cancellationToken = default);
}
