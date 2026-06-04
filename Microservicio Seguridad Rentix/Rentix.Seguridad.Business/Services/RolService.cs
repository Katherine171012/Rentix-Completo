using Rentix.Seguridad.Business.Common;
using Rentix.Seguridad.Business.DTOs.Rol;
using Rentix.Seguridad.Business.Exceptions;
using Rentix.Seguridad.Business.Interfaces;
using Rentix.Seguridad.Business.Mappers;
using Rentix.Seguridad.Business.Validators;
using Rentix.Seguridad.DataManagement.Interfaces;

namespace Rentix.Seguridad.Business.Services;

public class RolService : IRolService
{
    private readonly IRolDataService _rolDataService;

    public RolService(IRolDataService rolDataService) => _rolDataService = rolDataService;

    public async Task<RolResponse> CrearRolAsync(CrearRolRequest request, CancellationToken cancellationToken = default)
    {
        var errors = RolValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear rol", errors);

        var result = await _rolDataService.CrearAsync(request.ToDataModel(), cancellationToken);
        return result.ToResponse();
    }

    public async Task<OperationResult> ActualizarRolAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default)
    {
        var errors = RolValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar rol", errors);

        var rol = await _rolDataService.ObtenerPorIdAsync(request.IdRol, cancellationToken);
        if (rol == null)
            throw new NotFoundException($"Rol con ID {request.IdRol} no encontrado.");

        var model = request.ToDataModel();
        model.RowVersion = rol.RowVersion;
        await _rolDataService.ActualizarAsync(model, cancellationToken);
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
        if (rol == null)
            throw new NotFoundException($"Rol con ID {idRol} no encontrado.");

        await _rolDataService.EliminarLogicoAsync(idRol, cancellationToken);
        return OperationResult.Ok("Rol inactivado correctamente.");
    }
}
