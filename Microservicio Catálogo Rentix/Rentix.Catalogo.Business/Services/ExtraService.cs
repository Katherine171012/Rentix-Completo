using Rentix.Catalogo.Business.Common;
using Rentix.Catalogo.Business.DTOs.Extra;
using Rentix.Catalogo.Business.Exceptions;
using Rentix.Catalogo.Business.Interfaces;
using Rentix.Catalogo.Business.Mappers;
using Rentix.Catalogo.Business.Validators;
using Rentix.Catalogo.DataManagement.Interfaces;

namespace Rentix.Catalogo.Business.Services;

public class ExtraService : IExtraService
{
    private readonly IExtraDataService _data;

    public ExtraService(IExtraDataService data) => _data = data;

    public async Task<ExtraResponse> CrearExtraAsync(CrearExtraRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ExtraValidator.ValidarCreacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al crear servicio extra", errors);

        if (await _data.ExisteCodigoNormalizadoAsync(request.CodigoExtra, null, cancellationToken))
            throw new ConflictException("Ya existe un extra con ese código.");

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreExtra, null, cancellationToken))
            throw new ConflictException("Ya existe un extra con ese nombre.");

        var result = await _data.CrearAsync(request.ToDataModel(), cancellationToken);
        return result.ToResponse();
    }

    public async Task<ExtraResponse?> ObtenerPorIdAsync(int idExtra, CancellationToken cancellationToken = default)
    {
        var r = await _data.ObtenerPorIdAsync(idExtra, cancellationToken);
        return r?.ToResponse();
    }

    public async Task<IEnumerable<ExtraResponse>> ListarExtrasAsync(bool soloActivos = false, CancellationToken cancellationToken = default)
    {
        var list = await _data.ListarAsync(soloActivos, cancellationToken);
        return list.Select(x => x.ToResponse());
    }

    public async Task<OperationResult> ActualizarExtraAsync(ActualizarExtraRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ExtraValidator.ValidarActualizacion(request);
        if (errors.Count > 0)
            throw new ValidationException("Error al actualizar servicio extra", errors);

        var extra = await _data.ObtenerPorIdAsync(request.IdExtra, cancellationToken);
        if (extra == null)
            throw new NotFoundException($"Servicio extra con ID {request.IdExtra} no encontrado.");

        if (await _data.ExisteNombreNormalizadoAsync(request.NombreExtra, request.IdExtra, cancellationToken))
            throw new ConflictException("Ya existe otro extra con ese nombre.");

        await _data.ActualizarAsync(request.ToDataModel(), cancellationToken);
        return OperationResult.Ok("Servicio extra actualizado exitosamente.");
    }

    public async Task<OperationResult> InactivarExtraAsync(int idExtra, CancellationToken cancellationToken = default)
    {
        var extra = await _data.ObtenerPorIdAsync(idExtra, cancellationToken);
        if (extra == null)
            throw new NotFoundException($"Servicio extra con ID {idExtra} no encontrado.");

        await _data.EliminarLogicoAsync(idExtra, cancellationToken);
        return OperationResult.Ok("Extra inactivado correctamente.");
    }
}
