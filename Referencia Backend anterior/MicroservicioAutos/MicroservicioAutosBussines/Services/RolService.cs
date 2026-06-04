using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MicroservicioAutosBusiness.Common;
using MicroservicioAutosBusiness.DTOs.Rol;
using MicroservicioAutosBusiness.Exceptions;
using MicroservicioAutosBusiness.Interfaces;
using MicroservicioAutosBusiness.Mappers;
using MicroservicioAutosBusiness.Validators;
using MicroservicioAutosDataManagement.Interfaces;

namespace MicroservicioAutosBusiness.Services
{
    public class RolService : IRolService
    {
        private readonly IRolDataService _rolDataService;

        public RolService(IRolDataService rolDataService)
        {
            _rolDataService = rolDataService;
        }

        public async Task<RolResponse> CrearRolAsync(CrearRolRequest request, CancellationToken cancellationToken = default)
        {
            var errors = RolValidator.ValidarCreacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al crear rol", errors);

            var result = await _rolDataService.CrearAsync(request.ToDataModel(), cancellationToken);
            return result.ToResponse();
        }

        public async Task<OperationResult> ActualizarRolAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default)
        {
            var errors = RolValidator.ValidarActualizacion(request);
            if (errors.Count > 0) throw new ValidationException("Error al actualizar rol", errors);

            var rol = await _rolDataService.ObtenerPorIdAsync(request.IdRol, cancellationToken);
            if (rol == null) throw new NotFoundException($"Rol con ID {request.IdRol} no encontrado.");

            await _rolDataService.ActualizarAsync(request.ToDataModel(), cancellationToken);
            return OperationResult.Ok("Rol actualizado exitosamente.");
        }

        public async Task<RolResponse?> ObtenerPorIdAsync(int idRol, CancellationToken cancellationToken = default)
        {
            var result = await _rolDataService.ObtenerPorIdAsync(idRol, cancellationToken);
            return result?.ToResponse();
        }

        public async Task<IEnumerable<RolResponse>> ListarRolesAsync(CancellationToken cancellationToken = default)
        {
            var results = await _rolDataService.ListarAsync(cancellationToken);
            return results.Select(x => x.ToResponse());
        }

        public async Task<OperationResult> InactivarRolAsync(int idRol, CancellationToken cancellationToken = default)
        {
            var rol = await _rolDataService.ObtenerPorIdAsync(idRol, cancellationToken);
            if (rol == null) throw new NotFoundException($"Rol con ID {idRol} no encontrado.");

            await _rolDataService.EliminarLogicoAsync(idRol, cancellationToken);
            return OperationResult.Ok("Rol inactivado correctamente.");
        }
    }
}
